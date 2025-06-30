namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.Essentials.Epos.Domain.Web;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using MongoDB.Driver;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class EposClientStat
    {
        public int Processed { get; set; }

        public int Rejected { get; set; }

        public int Failed { get; set; }

        public int Done { get; set; }

        public int Contracts { get; set; }
    }

    public class EposClient : ICacheable, IHasId
    {
        private EposClientStat stat;

        public static readonly string Prefix = "easy4-epos";

        public EposClient() { }

        public EposClient(string id)
        {
            this.Id = id;

            this.MachineId = Environment.MachineName;

            this.LastRequest = Defaults.FirstDate;

            this.LastResponse = Defaults.FirstDate;

            // by default the status is undefined.
            this.Status = EServiceStatus.Undefined;
        }

        public string Id { get; set; }

        public string Key => $"{ContainerContext.Current.Configuration.AppKey}";

        /// <summary>
        /// in kubernetes the unique pod name e.g. easy4-epos-0.
        /// </summary>
        public string MachineId { get; set; }

        /// <summary>
        /// Status of current epos.
        /// </summary>
        public EServiceStatus Status { get; set; }

        /// <summary>
        /// Represents the amount of items in the queue of an epos-client. E.g. items in the storage being used which are not done or error.
        /// </summary>
        public int QueueLength { get; set; }

        public EposClientStat Stat
        {
            get
            {
                if (this.stat == null)
                {
                    this.stat = new EposClientStat();
                }

                return this.stat;
            }

            set { this.stat = value; }
        }

        /// <summary>
        /// Timestamp of the last successfully uploaded file.
        /// </summary>
        public DateTime LastRequest { get; set; }

        /// <summary>
        /// Timestamp of the last successfull download.
        /// <summary>
        /// </summary>
        public DateTime LastResponse { get; set; }

        /// <summary>
        /// combined status to determine if an epos is capable of accepting and submiting files.
        /// </summary>
        public bool IsOk => this.Status.HasFlag(EServiceStatus.Accept) && this.Status.HasFlag(EServiceStatus.Active) && !this.Status.HasFlag(EServiceStatus.Blocked);

        public bool IsDead => this.Status.HasFlag(EServiceStatus.Dead);

        public bool IsAccepting => this.Status.HasFlag(EServiceStatus.Accept);

        public object GetId() => this.Id;

        /// <summary>
        /// Will deliver the unique endpoint for the given pod e.g. epos-XXXXXXXXXX.
        /// </summary>
        /// <returns>string.</returns>
        public string GetEndpoint() => $"{ContainerContext.Current.Configuration.AppKey}-{this.Id}";

        /// <summary>
        /// to prevent typo error we declare it only once.
        /// </summary>
        /// <returns>The unique queue for the client e.g. queue:epos-XXXXXX.</returns>
        public string GetQueue() => $"queue:{this.GetEndpoint()}";

        /// <summary>
        /// Will reset the statisctics of the current epos client.
        /// </summary>
        public void Reset() => this.Stat = new EposClientStat();
    }

    public class EposLoadBalancer : ICacheHash
    {
        private readonly ICache cache;
        private readonly IMongoService mongo;
        private readonly ILogger logger;

        public EposLoadBalancer(
            ICache cache,
            IMongoService mongo,
            ILogger logger)
        {
            this.cache = cache;

            this.mongo = mongo;

            this.logger = logger;
        }

        public string DictKey => $"{ContainerContext.Current.Configuration.AppKey}-clients";

        /// <summary>
        /// Will get the epos client by the given key.
        /// </summary>
        /// <param name="key">Unique epos client id.</param>
        /// <returns>An object <see cref="EposClient"/>.</returns>
        public async Task<EposClient> GetClientAsync(string key) => await this.cache.HashGetAsync<EposClient>(this.DictKey, key);

        /// <summary>
        /// Will modify an entry in the heshset.
        /// </summary>
        /// <param name="key">Unique epos client id.</param>
        /// <param name="apply">Modificator.</param>
        /// <param name="current">If specified this one will be used.</param>
        /// <returns><see cref="Task"/> object.</returns>
        public async Task ModifyAsync(string key, Action<EposClient> apply, EposClient current = null)
        {
            current ??= await this.GetClientAsync(key);

            // do whatever you want here.
            apply.Invoke(current);

            await this.cache.HashSetAsync(this.DictKey, key, current);
        }

        public async Task UpdateAsync(EposClient client) => await this.cache.HashSetAsync(this.DictKey, client.Id, client);

        public async Task RemoveAsync(string id) => await this.cache.HashDeleteAsync(this.DictKey, id);

        /// <summary>
        /// Get the id which suits the orderID best.
        /// </summary>
        /// <param name="orderId">Simple orderid.</param>
        /// <returns>If previous requests were processed then it will return the uniqueid of the epos which processed it. If none of the epos-clients is ok then null.</returns>
        public async Task<EposClient> GetNextAsync(string orderId)
        {
            // we will get all items in the storage which contain this orderid.
            // var f = await EposFileMG.FilterAsync(this.mongo, orderId);

            var fc = await this.cache.GetObjectAsync<EposFileCache>(new EposFileCache(orderId).Key);

            string id = null;

            if (fc != null)
            {
                this.logger.LogDebug("FC found: " + JsonConvert.SerializeObject(fc));

                id = fc.ClientId;
            }
            else
            {
                var me = (await this.ListAsync())
                    .Where(x => x.Value.IsOk)
                    .OrderBy(x => x.Value.Stat.Rejected)
                        .ThenBy(x => x.Value.Stat.Done)
                    .FirstOrDefault();

                if (me.Value != null)
                {
                    id = me.Key;

                    fc = new EposFileCache(orderId)
                    {
                        ClientId = id
                    };

                    this.logger.LogDebug("Free client " + id + ": " + JsonConvert.SerializeObject(me.Value));

                    await this.cache.SetObjectAsync(fc);
                }
            }

            return id == null ? null : await this.GetClientAsync(id);
        }

        public async Task<IDictionary<string, EposClient>> ListAsync() => await this.cache.HashGetAllAsync<EposClient>(this.DictKey);

        public async Task<EposClient> ResetAsync(string key)
        {
            var c = await this.GetClientAsync(key);

            if (c == null)
            {
                throw new EasyException(ErrorCodes.Container.Epos.ClientNotFound);
            }

            c.Reset();

            return c;
        }

        public async Task<EposClient> ChangeAsync(string key, Action<EposClient> apply)
        {
            var c = await this.GetClientAsync(key);

            if (c == null)
            {
                throw new EasyException(ErrorCodes.Container.Epos.ClientNotFound);
            }

            apply?.Invoke(c);

            return c;
        }
    }

    /// <summary>
    /// Dummy class for dependency injection and endpoint.
    /// </summary>
    public class EposContextConfig
    {
        private readonly EposSettings settings;

        public EposContextConfig(IOptionsMonitor<EposSettings> settings)
        {
            this.settings = settings.CurrentValue;
        }

        public string GetEndpoint() => new EposClient(EposContext.ExtractUniqueId(this.settings.UserId)).GetEndpoint();
    }

    public class EposContext
    {
        private readonly ICache cache;

        private readonly IMongoService mongo;

        private readonly EposSettings settings;

        private readonly ILogger<EposContext> logger;

        private readonly IBus bus;

        private EposClient client;

        public EposContext(
            ILogger<EposContext> logger,
            IOptionsMonitor<EposSettings> settings,
            ICache cache,
            IBus bus,
            IMongoService mongo)
        {
            this.logger = logger;

            this.cache = cache;

            this.settings = settings.CurrentValue;

            this.logger.LogWarning($"Epos configuration {JsonConvert.SerializeObject(this.settings)}");

            this.mongo = mongo;

            this.bus = bus;

            this.Balancer = new EposLoadBalancer(this.cache, this.mongo, this.logger);

            this.InitAsync().Wait();

            settings.OnChange((vals) =>
            {
                this.logger.LogWarning($"Settings changed {this.client.MachineId}");

                this.settings.Status = vals.Status;
            });
        }

        public EposLoadBalancer Balancer { get; private set; }

        public EposSettings Settings => this.settings;

        public EposClient Client => this.client;

        /// <summary>
        /// Unique identifier of an epos client. 4086009833360-0001 => 8333600001".
        /// </summary>
        public string UniqeClientId => EposContext.ExtractUniqueId(this.settings.UserId);

        public static string ExtractUniqueId(string input) => $"{input.Substring(7, 6)}{input.Substring(14, 4)}";

        public static string NormalizeOrderId(string orderId) => orderId.Replace(Constants.FileExtension.DotXml, string.Empty).Replace(Constants.FileExtension.DotPdf, string.Empty);

        /// <summary>
        /// Will modify current epos-client.
        /// </summary>
        /// <param name="apply">Applicator.</param>
        /// <returns><see cref="Task"/>.</returns>
        public async Task ModifyMe(Action<EposClient> apply) => await this.Balancer.ModifyAsync(this.UniqeClientId, apply, this.client);

        public async Task<EposFile> FilterFileAsync(string orderId)
        {
            var all = await this.mongo.FilterIdAsync<EposFile>(EposContext.NormalizeOrderId(orderId));

            return all.Any() ? all.First() : null;
        }

        /// <summary>
        /// Will load an epos file by id.
        /// </summary>
        /// <param name="fileId">Id of file.</param>
        /// <returns><<see cref="EposFile"/> or null.</returns>
        public async Task<EposFile> GetFileAsync(string fileId) => await this.mongo.FindAsync<EposFile>(fileId);

        /// <summary>
        /// If a file for the given id exists it will be loaded and put through the apply method.
        /// </summary>
        /// <param name="id">id of an xml.</param>
        /// <param name="apply">Applicator.</param>
        /// <returns><see cref="EposFile"/> or null.</returns>
        public async Task<EposFile> ModifyFileAsync(string id, Action<EposFile> apply)
        {
            var m = await this.mongo.FindAsync<EposFile>(id);

            if (m != null)
            {
                apply.Invoke(m);

                await this.mongo.AddUpdateAsync(m);
            }
            else
            {
                this.logger.LogInformation($"File with id {id} not found");
            }

            return null;
        }

        /// <summary>
        /// Will deliver all clients as they are in the cache.
        /// </summary>
        /// <returns>List of <see cref="EposClient"/>.</returns>
        public async Task<IEnumerable<EposClient>> StatusAsync() => (await this.Balancer.ListAsync()).Select(x => x.Value).ToList();

        /// <summary>
        /// Will modify the status of current client.
        /// </summary>
        /// <param name="status">Target <see cref="EServiceStatus"/></param>
        /// <param name="append">If true will apend the status to current otherwiese will overwrite it.</param>
        /// <returns><see cref="Task"/>.</returns>
        public async Task AppendStatusAsync(EServiceStatus status, bool append)
        {
            if (append)
            {
                if ((int)status > 0)
                {
                    this.client.Status |= status;
                }
                else
                {
                    this.client.Status &= status;
                }
            }
            else
            {
                this.client.Status = status;
            }

            this.logger.LogInformation("Status changed[" + this.UniqeClientId + "]: " + this.client.Status);

            await this.Balancer.UpdateAsync(this.client);
        }

        public async Task UploadAsync(EposFile file)
        {
            if (string.IsNullOrEmpty(file.EposClientId))
            {
                throw new EasyException(ErrorCodes.Container.Epos.MissingClientId);
            }

            var client = new EposClient();

            this.logger.LogDebug($"Upload file {file.Id} order: {file.OrderId} status: {file.Status} and pod {file.EposClientId}");

            client = await this.Balancer.GetClientAsync(file.EposClientId);

            if (client == null)
            {
                this.logger.LogInformation($"Client failure {file.Id} with status {JsonConvert.SerializeObject(await this.Balancer.ListAsync())}");
            }

            this.logger.LogInformation($"File {file.Id} routed to {client.GetQueue()}");

            await this.ModifyMe((x) => { x.Stat.Processed++; });

            ISendEndpoint sendEndpoint = await this.bus.GetSendEndpoint(new Uri(client.GetQueue()));

            await sendEndpoint.Send<IEposRequestMessage>(new
            {
                Id = file.Id,
                Filename = file.Filename,
                Requestor = file.Creator,
                Xml = file.Content,
                IsLegacy = true,
                InputCreated = DateTime.Now,
            });
        }

        public async Task<IEnumerable<EposFile>> GetRejectedFilesAsync()
        {
            try
            {
                var rejectedFiles = await this.mongo.GetAsync(Builders<EposFile>.Filter.Eq(x => x.EposClientId, this.Client.Id)
                    & Builders<EposFile>.Filter.Eq(x => x.Status, (int)EEposFileStatus.Rejected));

                return rejectedFiles;
            }
            catch (Exception ex)
            {
                this.logger.LogError(new Exception("Error get rejected", ex).ToString());

                throw ex;
            }
        }

        public async Task Archive(object model)
        {
            try
            {
                await this.bus.Publish<IBlobFileUploadRequest>(model);
            }
            catch (Exception e)
            {
                this.logger.LogError(e.ToDetailedString());
            }
        }

        private async Task InitAsync()
        {
            this.client = await this.Balancer.GetClientAsync(this.UniqeClientId);

            // not yet present.
            if (this.client == null)
            {
                this.client = new EposClient(this.UniqeClientId)
                {
                    // if not set explicitly in the config is - active and accepting files.
                    Status = this.settings.Status != EServiceStatus.Undefined ? this.settings.Status : EServiceStatus.Active | EServiceStatus.Accept
                };

                await this.Balancer.UpdateAsync(this.client);
            }

            this.logger.LogInformation($"Initiated {this.client.Key} {this.client.MachineId}");
        }
    }
}
