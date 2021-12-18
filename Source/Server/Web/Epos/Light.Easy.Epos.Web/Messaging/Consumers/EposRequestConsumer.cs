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
    using System;
    using Microsoft.Extensions.Options;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Web.Messaging.Sagas;
    using Microsoft.Extensions.Logging;
    using System.Xml.XPath;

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
            this.logger.LogDebug($"Make request to epos: {context.Message.CorrelationId}");

            EposState sagaState = await this.cache.GetObjectAsync<EposState>(context.Message.CorrelationId.ToString());

            if (sagaState != null && sagaState.XmlRequestBytes != null)
            {
                await cache.HashSetAsync(EposStateMachine.OrderToCorrelationMapHashKey, sagaState.OrderId, sagaState.CorrelationId);

                var res = await this.eposClientService.MakeRequest(new MemoryStream(sagaState.XmlRequestBytes));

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
                            Guid responseCorrelationId = await cache.HashGetAsync<Guid>(EposStateMachine.OrderToCorrelationMapHashKey, orderId);
                            if (responseCorrelationId != Guid.Empty)
                            {
                                sagaState = await this.cache.GetObjectAsync<EposState>(responseCorrelationId.ToString());
                                if (sagaState != null)
                                {
                                    sagaState.IsOkey = res.EposServerStatus == 0; //!resp.HasError();
                                    sagaState.IsPdf = res.IsPdf;

                                    if (res.IsPdf)
                                    {
                                        byte[] pdfBytes = resp.ExtractPdfFromXmlResponse();
                                        sagaState.XmlResponseBytes = pdfBytes;
                                    }
                                    else
                                    {
                                        using var ms = new MemoryStream();
                                        resp.Save(ms);
                                        sagaState.XmlResponseBytes = ms.ToArray();
                                    }

                                    await cache.SetObjectAsync(responseCorrelationId.ToString(), sagaState);

                                    await context.Publish<IEposResponseMessage>(new
                                    {
                                        CorrelationId = responseCorrelationId
                                    });
                                }
                            }

                            await cache.HashDeleteAsync(EposStateMachine.OrderToCorrelationMapHashKey, orderId);

                            string respId = resp.GetResponseIdFromDocument("responses");
                            if (respId != null)
                            {
                                respIds.Add(respId);
                            }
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
}
