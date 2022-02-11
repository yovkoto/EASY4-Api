namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using System.IO;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Domain.Xml.Extensions;
    using System.Collections.Generic;
    using Light.Easy.Domain.Abstractions;
    using Microsoft.Extensions.Options;
    using Light.Easy.Epos.Domain.Configuration;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using System;
    using Medallion.Threading.Redis;
    using StackExchange.Redis.Extensions.Core.Abstractions;

    public class EposRequestConsumer : IConsumer<IEposRequestMessage>
    {
        private readonly IEposClientService eposClientService;
        private readonly ICache cache;
        private readonly IRedisDatabase cacheInternalDb;
        private readonly EposSettings options;
        private readonly ILogger logger;

        public EposRequestConsumer(IEposClientService eposClientService, ICache cache, IRedisDatabase cacheInternalDb, IOptionsMonitor<EposSettings> options, ILogger<EposRequestConsumer> logger)
        {
            this.eposClientService = eposClientService;
            this.cache = cache;
            this.cacheInternalDb = cacheInternalDb;
            this.options = options.CurrentValue;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<IEposRequestMessage> context)
        {
            using MemoryStream stream = new MemoryStream();
            await (await context.Message.Xml.Value).CopyToAsync(stream);
            stream.Seek(0, SeekOrigin.Begin);
            var inputDoc = XDocument.Load(stream);
            string orderId = inputDoc.GetOrderIdFromDocument();
            this.logger.LogDebug("Make request to epos: {OrderId} {FileName} {Xml}", orderId, context.Message.FileName, inputDoc.ToString());

            if (!string.IsNullOrEmpty(orderId))
            {
                await cache.SetObjectAsync($"{orderId}_Created", context.Message.InputCreated, 60);
            }

            await context.Publish<IBlobFileUploadRequest>(new
            {
                ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposInput,
                BlobName = context.Message.FileName,
                ContentType = "application/xml",
                Data = stream.ToArray()
            });

            var res = await this.eposClientService.MakeRequest(stream);
            if (res != null)
            {
                var doc = XDocument.Load(res.Xml);
                var responses = doc.ChunkDocument();

                List<string> respIds = new List<string>();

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
                                Data = pdfBytes
                            });
                        }

                        MemoryStream ms = new MemoryStream();
                        resp.Save(ms);
                        ms.Seek(0, SeekOrigin.Begin);

                        string fileName;
                        bool filenameIsUnique = false;
                        do
                        {
                            DateTime now = DateTime.Now;
                            if (hasError)
                            {
                                fileName = $"{now:yyyy-MM-dd-hh-mm-ss}-{orderId}.xml";
                            }
                            else
                            {
                                fileName = $"{now:yyyy-MM-dd-hh-mm-ss}-ResponseRequest.xml.combined.{i}";
                            }

                            var myDistributedLock = new RedisDistributedLock(fileName, cacheInternalDb.Database);
                            using var handle = myDistributedLock.TryAcquire();
                            if (handle != null)
                            {
                                filenameIsUnique = true;
                            }
                            else
                            {
                                i++;
                            }
                        }
                        while (!filenameIsUnique);

                        this.logger.LogDebug($"Response from epos: IsPdf: {res.IsPdf}, HasError: {hasError}, {{OrderId}} {{FileName}} {{Xml}}", orderId, fileName, doc.ToString());

                        var bytes = ms.ToArray();

                        await context.Publish<IEposOutputMessage>(new
                        {
                            res.IsPdf,
                            HasError = hasError,
                            OrderId = orderId,
                            FileName = fileName,
                            Xml = bytes,
                            OutputRecieved = DateTime.Now,
                            context.Message.InputCreated
                        });

                        //// save to blob based on if is pdf or if it has error or just its output file etc
                        //await context.Publish<IBlobFileUploadRequest>(new
                        //{
                        //    ContainerName = hasError ? Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposError : Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposOutput,
                        //    BlobName = fileName,
                        //    ContentType = "application/xml",
                        //    Data = bytes
                        //});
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
}
