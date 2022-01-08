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

    public class EposRequestConsumer : IConsumer<IEposRequestMessage>
    {
        private readonly IEposClientService eposClientService;
        private readonly ICache cache;
        private readonly EposSettings options;
        private readonly ILogger logger;

        public EposRequestConsumer(IEposClientService eposClientService, ICache cache, IOptionsMonitor<EposSettings> options, ILogger<EposRequestConsumer> logger)
        {
            this.eposClientService = eposClientService;
            this.cache = cache;
            this.options = options.CurrentValue;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<IEposRequestMessage> context)
        {
            this.logger.LogDebug($"Make request to epos");

            var stream = (MemoryStream)(await context.Message.Xml.Value);
            await context.Publish<IBlobFileUploadRequest>(new
            {
                ContainerName = Light.Easy.Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposInput,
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

                foreach (var resp in responses)
                {
                    string orderId = resp.GetOrderIdFromDocument();

                    if (orderId != null)
                    {
                        MemoryStream ms;
                        if (res.IsPdf)
                        {
                            byte[] pdfBytes = resp.ExtractPdfFromXmlResponse();
                            ms = new MemoryStream(pdfBytes);
                        }
                        else
                        {
                            ms = new MemoryStream();
                            resp.Save(ms);
                        }

                        ms.Seek(0, SeekOrigin.Begin);

                        this.logger.LogDebug($"Publishing: IsPdf:{res.IsPdf}, HasError:{res.EposServerStatus != 0}, OrderId:{orderId}, FileName:{context.Message.FileName}");

                        await context.Publish<IEposOutputMessage>(new
                        {
                            res.IsPdf,
                            HasError = res.EposServerStatus != 0,
                            OrderId = orderId,
                            context.Message.FileName,
                            Xml = ms
                        });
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
