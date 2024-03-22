namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.BusinessLogic.Xml.Extensions;
    using Light.Easy.Epos.Domain;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Medallion.Threading.Redis;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using StackExchange.Redis.Extensions.Core.Abstractions;

    public class EposRequestConsumerBase
    {
        protected readonly ILogger Logger;
        protected readonly IEposLoadService LoadService;
        protected readonly ICache Cache;

        private readonly IEposClientService eposClientService;
        private readonly IRedisDatabase cacheInternalDb;
        private readonly IBus bus;
        protected readonly EposSettings settings;

        protected EposRequestConsumerBase(
            IEposClientService eposClientService,
            ICache cache,
            IRedisDatabase cacheInternalDb,
            ILogger<EposRequestConsumer> logger,
            IEposLoadService loadService,
            IBus bus,
            IOptionsMonitor<EposSettings> settings)
        {
            this.eposClientService = eposClientService;
            this.Cache = cache;
            this.cacheInternalDb = cacheInternalDb;
            this.Logger = logger;
            this.LoadService = loadService;
            this.bus = bus;
            this.settings = settings.CurrentValue;
        }

        protected async Task Consume(ConsumeContext<IEposRequestBasicMessage> context, string endpointName)
        {
            Stream tt = await context.Message.Xml.Value;
            MemoryStream stream = new MemoryStream();
            await tt.CopyToAsync(stream);

            if (stream.Position != 0)
                stream.Seek(0, SeekOrigin.Begin);

            XDocument inputDoc = XDocument.Load(stream);
            string orderId = inputDoc.GetOrderIdFromDocument();
            Logger.LogDebug("Make request to epos: {OrderId} {FileName} {Xml}", orderId, context.Message.FileName, inputDoc.ToString());

            if (!string.IsNullOrEmpty(orderId))
            {
                await this.Cache.SetObjectAsync($"{orderId}_Created", context.Message.InputCreated, 60);
                await this.Cache.SetObjectAsync($"{orderId}_Requestor", context.Message.Requestor, 60);
            }

            await context.Publish<IBlobFileUploadRequest>(new
            {
                ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposInput,
                BlobName = context.Message.FileName,
                ContentType = "application/xml",
                Data = stream.ToArray(),
            });

            var res = await eposClientService.MakeRequest(stream);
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
                            var pdfBytes = resp.ExtractPdfFromXmlResponse();
                            await this.SendMessageToEposClient(context, endpointName, res, hasError, orderId, $"{orderId}.pdf", pdfBytes);
                        }

                        int index = endpointName.IndexOf("epos-request-", StringComparison.Ordinal);
                        string podName = "";
                        if (index != -1)
                        {
                            string machineName = endpointName[(index + "epos-request-".Length)..];
                            podName = machineName;

                            var isEposClientFreeze = await this.LoadService.CheckIsEposClientFreezeForMoreThanFiveMinutes(machineName);

                            if (isEposClientFreeze)
                            {
                                this.Logger.LogInformation($"Epos client {machineName} is freeze for more than five minutes");
                            }
                        }

                        MemoryStream ms = new MemoryStream();
                        resp.Save(ms);
                        ms.Seek(0, SeekOrigin.Begin);

                        RedisDistributedLockHandle distributedLockHandle;
                        string fileName;

                        do
                        {
                            DateTime now = DateTime.Now;
                            fileName = hasError
                                ? $"{now:yyyy-MM-dd-hh-mm-ss}-{orderId}-{podName}.xml"
                                : $"{now:yyyy-MM-dd-hh-mm-ss}-ResponseRequest.xml.combined.{i + j++}-{podName}";

                            var myDistributedLock = new RedisDistributedLock(fileName, this.cacheInternalDb.Database);
                            distributedLockHandle = await myDistributedLock.TryAcquireAsync();
                        } while (distributedLockHandle == null);

                        this.Logger.LogDebug(
                            $"Response from epos: IsPdf: {res.IsPdf}, HasError: {hasError}, {{OrderId}} {{FileName}} {{Xml}}",
                            orderId, fileName, doc.ToString());

                        var bytes = ms.ToArray();
                        await this.SendMessageToEposClient(context, endpointName, res, hasError, orderId, fileName, bytes);
                    }

                    string respId = resp.GetResponseIdFromDocument();
                    if (respId != null)
                        respIds.Add(respId);
                }

                if (respIds.Count > 0)
                    await this.eposClientService.AckResponses(respIds);
            }
        }

        private async Task SendMessageToEposClient(
            ConsumeContext<IEposRequestBasicMessage> context,
            string endpointName,
            EposResponse<Stream> res,
            bool hasError,
            string orderId,
            string fileName,
            byte[] bytes)
        {
            this.Logger.LogInformation($"Sending request to {endpointName}");

            var serviceAddress = new Uri($"queue:{endpointName}");
            var sendEndpoint = await this.bus.GetSendEndpoint(serviceAddress);

            var messageRequest = new
            {
                res.IsPdf,
                context.Message.Requestor,
                HasError = hasError,
                OrderId = orderId,
                FileName = fileName,
                Xml = bytes,
                OutputReceived = DateTime.Now,
                context.Message.InputCreated,
            };

            // send to the specific epos pod
            await sendEndpoint.Send<IEposOutputMessage>(messageRequest);
            // send to the consumer and send the message to 120 or 121 server and give it to the parser
            await this.bus.Publish<IEposOutputMessage>(messageRequest);

            this.Logger.LogInformation($"Request sent to {endpointName}");
        }
    }

    //// save to blob based on if is pdf or if it has error or just its output file etc
    // await context.Publish<IBlobFileUploadRequest>(new
    // {
    //    ContainerName = hasError ? Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposError : Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposOutput,
    //    BlobName = fileName,
    //    ContentType = "application/xml",
    //    Data = bytes
    // });
}
