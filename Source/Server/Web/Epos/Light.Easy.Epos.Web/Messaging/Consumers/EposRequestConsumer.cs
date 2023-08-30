namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using GreenPipes;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.BusinessLogic.Xml.Extensions;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using Medallion.Threading.Redis;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using StackExchange.Redis.Extensions.Core.Abstractions;

    public class EposOutputMessageConsumerDefinition : MassTransit.Definition.ConsumerDefinition<EposRequestConsumer>
    {
        public const int RetryCount = 3;
        public const int RetryInterval = 5_000;
        public const int ThreadsCount = 2;

        public EposOutputMessageConsumerDefinition()
        {
            // override the default endpoint name, for whatever reason
            this.EndpointName = $"epos-request-{Environment.MachineName}";

            // limit the number of messages consumed concurrently
            // this applies to the consumer only, not the endpoint; needs to be > 0
            this.ConcurrentMessageLimit = ThreadsCount;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<EposRequestConsumer> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class EposRequestConsumerBase
    {
        private readonly IEposClientService eposClientService;
        private protected ICache cache;
        private readonly IBus _bus;
        private readonly IRedisDatabase cacheInternalDb;
        private readonly ILogger logger;

        public EposRequestConsumerBase(IEposClientService eposClientService, ICache cache, IRedisDatabase cacheInternalDb, ILogger<EposRequestConsumer> logger, IBus bus)
        {
            this.eposClientService = eposClientService;
            this.cache = cache;
            this.cacheInternalDb = cacheInternalDb;
            this.logger = logger;
            this._bus = bus;
        }

        public EposRequestConsumerBase(IEposClientService eposClientService, ICache cache, IRedisDatabase cacheInternalDb, ILogger<EposOutputConsumer> logger, IBus bus)
        {
            this.eposClientService = eposClientService;
            this.cache = cache;
            this.cacheInternalDb = cacheInternalDb;
            this.logger = logger;
            this._bus = bus;
        }

        public virtual async Task Consume(ConsumeContext<IEposRequestBasicMessage> context)
        {
            MemoryStream stream = await context.Message.Xml.Value as MemoryStream;
            if (stream.Position != 0)
            {
                stream.Seek(0, SeekOrigin.Begin);
            }

            XDocument inputDoc = XDocument.Load(stream);
            string orderId = inputDoc.GetOrderIdFromDocument();
            this.logger.LogDebug("Make request to epos: {OrderId} {FileName} {Xml}", orderId, context.Message.FileName, inputDoc.ToString());

            if (!string.IsNullOrEmpty(orderId))
            {
                await this.cache.SetObjectAsync($"{orderId}_Created", context.Message.InputCreated, 60);
                await this.cache.SetObjectAsync($"{orderId}_Requestor", context.Message.Requestor, 60);
            }

            await context.Publish<IBlobFileUploadRequest>(new
            {
                ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposInput,
                BlobName = context.Message.FileName,
                ContentType = "application/xml",
                Data = stream.ToArray(),
            });

            var res = await this.eposClientService.MakeRequest(stream);
            if (res != null)
            {
                var doc = XDocument.Load(res.Xml);
                var responses = doc.ChunkDocument();

                List<string> respIds = new List<string>();
                int j = 0;
                for (int i = 0; i < responses.Count; i++)
                {
                    var resp = responses[i];

                    if (!string.IsNullOrEmpty(orderId))
                    {
                        bool hasError = res.EposServerStatus != 0;
                        if (res.IsPdf)
                        {
                            byte[] pdfBytes = resp.ExtractPdfFromXmlResponse();
                            await context.Publish<IBlobFileUploadRequest>(new
                            {
                                ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposDones,
                                BlobName = $"docs/{orderId}.pdf",
                                ContentType = "application/pdf",
                                Data = pdfBytes,
                            });
                        }

                        MemoryStream ms = new MemoryStream();
                        resp.Save(ms);
                        ms.Seek(0, SeekOrigin.Begin);

                        RedisDistributedLockHandle distributedLockHandle = null;
                        string fileName;

                        do
                        {
                            DateTime now = DateTime.Now;
                            if (hasError)
                            {
                                fileName = $"{now:yyyy-MM-dd-hh-mm-ss}-{orderId}.xml";
                            }
                            else
                            {
                                fileName = $"{now:yyyy-MM-dd-hh-mm-ss}-ResponseRequest.xml.combined.{i + j++}";
                            }

                            var myDistributedLock = new RedisDistributedLock(fileName, this.cacheInternalDb.Database);
                            distributedLockHandle = await myDistributedLock.TryAcquireAsync();
                        }
                        while (distributedLockHandle == null);

                        this.logger.LogDebug($"Response from epos: IsPdf: {res.IsPdf}, HasError: {hasError}, {{OrderId}} {{FileName}} {{Xml}}", orderId, fileName, doc.ToString());

                        var bytes = ms.ToArray();

                        await context.Publish<IEposOutputMessage>(new
                        {
                            res.IsPdf,
                            context.Message.Requestor,
                            HasError = hasError,
                            OrderId = orderId,
                            FileName = fileName,
                            Xml = bytes,
                            OutputRecieved = DateTime.Now,
                            context.Message.InputCreated,
                        });

                        //// save to blob based on if is pdf or if it has error or just its output file etc
                        // await context.Publish<IBlobFileUploadRequest>(new
                        // {
                        //    ContainerName = hasError ? Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposError : Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposOutput,
                        //    BlobName = fileName,
                        //    ContentType = "application/xml",
                        //    Data = bytes
                        // });
                    }

                    string respId = resp.GetResponseIdFromDocument();
                    if (respId != null)
                    {
                        respIds.Add(respId);
                    }
                }

                if (respIds.Count > 0)
                {
                    await this.eposClientService.AckResponses(respIds);
                }
            }
        }
    }

    public class EposRequestConsumer : EposRequestConsumerBase, IConsumer<IEposRequestMessage>
    {
        public EposRequestConsumer(IEposClientService eposClientService, ICache cache, IRedisDatabase cacheInternalDb, ILogger<EposRequestConsumer> logger, IBus bus)
            : base(eposClientService, cache, cacheInternalDb, logger, bus)
        {
        }

        public async Task Consume(ConsumeContext<IEposRequestMessage> context)
        {
            await base.Consume(context);
        }
    }

    public class EposOutputConsumer : EposRequestConsumerBase, IConsumer<IEposOutputMessage>, IDisposable
    {
        private readonly ICache cache;
        private readonly IBus bus;
        private readonly SemaphoreSlim _messageSemaphore = new SemaphoreSlim(1);

        public EposOutputConsumer(IEposClientService eposClientService, ICache cache, IRedisDatabase cacheInternalDb, ILogger<EposOutputConsumer> logger, IBus bus)
            : base(eposClientService, cache, cacheInternalDb, logger, bus)
        {
            this.cache = cache;
            this.bus = bus;
        }

        public async Task Consume(ConsumeContext<IEposOutputMessage> context)
        {
            await this._messageSemaphore.WaitAsync(); // Wait for semaphore to be available

            try
            {
                byte[] xml = await context.Message.Xml.Value;
                OperationContextTyped<CustomerDTO> loginData = await this.cache.GetObjectAsync<OperationContextTyped<CustomerDTO>>("LoginData");

                CustomerLogin customerLogin = null;
                if (loginData != null)
                {
                    loginData.Unwrap();
                    CustomerDTO customer = (CustomerDTO)loginData.Model;
                    customerLogin = customer.Login;
                }

                await this.bus.Publish(new EposOutputMessage()
                {
                    UpdatedLoginData = JsonConvert.SerializeObject(customerLogin),
                    XML = xml,
                });
            }
            finally
            {
                this._messageSemaphore.Release();
            }
        }

        public void Dispose()
        {
            if (this._messageSemaphore != null)
            {
                this._messageSemaphore.Dispose();
            }
        }
    }
}
