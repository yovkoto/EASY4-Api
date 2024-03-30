namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Epos.Domain.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using Light.Easy.Domain.Common.Extensions;

    public class EposClient : ICacheable, IHasId
    {
        public static readonly string Prefix = "easy4-epos";

        public EposClient(string id)
        {
            this.Id = id;

            this.MachineId = Environment.MachineName;

            this.LastRequest = Defaults.FirstDate;

            this.LastResponse = Defaults.FirstDate;

            // by default the status is undefined.
            this.Status = EServiceStatus.Undefined;
        }

        public string Id { get; private set; }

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

        /// <summary>
        /// Timestamp of the last successfully uploaded file.
        /// </summary>
        public DateTime LastRequest { get; set; }

        /// <summary>
        /// <summary>
        /// Timestamp of the last successfull download.
        /// </summary>
        public DateTime LastResponse { get; set; }

        /// <summary>
        /// combined status to determine if an epos is capable of accepting and submiting files.
        /// </summary>
        public bool IsOk => this.Status.HasFlag(EServiceStatus.Accept) && this.Status.HasFlag(EServiceStatus.Active) && !this.Status.HasFlag(EServiceStatus.Blocked);

        public bool IsDead => this.Status.HasFlag(EServiceStatus.Dead);

        public object GetId() => this.Id;
    }

    public class EposLoadBalancer : ICacheHash
    {
        private readonly ICache cache;

        private readonly IMongoService mongo;

        public EposLoadBalancer(ICache cache, IMongoService mongo)
        {
            this.cache = cache;

            this.mongo = mongo;
        }

        public string DictKey => $"{ContainerContext.Current.Configuration.AppKey}-clients";

        /// <summary>
        /// Will get the epos client by the given key.
        /// </summary>
        /// <param name="key">Unique epos client id.</param>
        /// <returns>An object <see cref="EposClient"/>.</returns>
        public async Task<EposClient> GetClientAsync(string key)
        {
            string eposClient = await this.cache.HashGetAsync<string>(this.DictKey, key);

            EposClient eposData = JsonConvert.DeserializeObject<EposClient>(eposClient);

            return eposData;
        }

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

        /// <summary>
        /// Get the id which suits the orderID best.
        /// </summary>
        /// <param name="orderId">Simple orderid.</param>
        /// <returns>If previous requests were processed then it will return the uniqueid of the epos which processed it. If none of the epos-clients is ok then null.</returns>
        public async Task<string> GetNextAsync(string orderId)
        {
            // we will get all items in the storage which contain this orderid.
            var f = await EposFileMG.FilterAsync(this.mongo, orderId);

            if (f != null && f.Count() > 0)
            {
                return f.First().Id;
            }
            else
            {
                var me = (await this.GetAll()).Where(x => x.Value.IsOk).OrderBy(x => x.Value.QueueLength).FirstOrDefault();

                if (me.Value != null)
                {
                    return me.Value.Id;
                }
            }

            return null;
        }

        public async Task<IDictionary<string, EposClient>> GetAll()
        {
            Dictionary<string, EposClient> data = new Dictionary<string, EposClient>();

            var clients = await this.cache.HashGetAllAsync<string>(this.DictKey);

            foreach (KeyValuePair<string, string> client in clients)
            {
                EposClient eposClient = JsonConvert.DeserializeObject<EposClient>(client.Value);

                data.Add(client.Key, eposClient);
            }

            return data;
        }
    }

    public class EposContext
    {
        private readonly ICache cache;

        private readonly IMongoService mongo;

        private readonly EposSettings settings;

        private readonly ILogger<EposContext> logger;

        private EposClient client;

        public EposContext(
            ILogger<EposContext> logger,
            IOptionsMonitor<EposSettings> settings,
            ICache cache,
            IMongoService mongo)
        {
            this.logger = logger;

            this.cache = cache;

            this.settings = settings.CurrentValue;

            this.mongo = mongo;

            this.Balancer = new EposLoadBalancer(this.cache, this.mongo);

            this.InitAsync().Wait();

            settings.OnChange((vals) =>
            {
                this.logger.LogWarning($"Settings changed {this.client.MachineId}");

                this.settings.Status = vals.Status;
            });
        }

        /// <summary>
        /// Will deliver the unique endpoint for the given pod e.g. epos-XXXXXXXXXX.
        /// </summary>
        public string Endpoint => $"{ContainerContext.Current.Configuration.AppKey}-{this.UniqeClientId}";

        /// <summary>
        /// to prevent typo error we declare it only once.
        /// </summary>
        public string Queue => $"queue:{this.Endpoint}";

        public EposLoadBalancer Balancer { get; private set; }

        public EposSettings Settings => this.settings;

        public EposClient Client => this.client;

        /// <summary>
        /// Unique identifier of an epos client. 4086009833360-0001 => 8333600001".
        /// </summary>
        public string UniqeClientId => EposContext.ExtractUniqueId(this.settings.UserId);

        public static string ExtractUniqueId(string input) => $"{input.Substring(7, 6)}{input.Substring(14, 4)}";

        public async Task ModifyMe(Action<EposClient> apply) => await this.Balancer.ModifyAsync(this.UniqeClientId, apply, this.client);

        /// <summary>
        /// Will deliver all clients as they are in the cache.
        /// </summary>
        /// <returns>List of <see cref="EposClient"/>.</returns>
        public async Task<IEnumerable<EposClient>> StatusAsync() => (await this.Balancer.GetAll()).Select(x => x.Value).ToList();

        private async Task InitAsync()
        {
            this.client = await this.Balancer.GetClientAsync(this.UniqeClientId);

            // not yet present.
            if (this.client == null)
            {
                this.client = new EposClient(this.UniqeClientId)
                {
                    // if not set explicitly in the config is - active and accepting files.
                    Status = this.settings.Status != EServiceStatus.Undefined ? this.settings.Status : EServiceStatus.Accept | EServiceStatus.Accept
                };

                await this.Balancer.UpdateAsync(this.client);
            }
        }
    }
}
