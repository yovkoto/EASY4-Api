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
    using Light.Easy.Epos.Web.Messaging.Sagas;
    using Microsoft.Extensions.Options;
    using Light.Easy.Epos.Domain.Configuration;
    using Microsoft.Extensions.Logging;

    public class EposCheckResponseConsumer : IConsumer<IEposCheckMessage>
    {
        private readonly IEposClientService eposClientService;
        private readonly ICache cache;
        private readonly EposSettings options;
        private readonly ILogger logger;

        const string EposCheckResponseConsumerLockCacheKey = "epos:LastEposCheck";
        const string EposCheckResponseRunningKey = "epos:CheckRunning";

        static object _lock = new object();

        public EposCheckResponseConsumer(IEposClientService eposClientService, ICache cache, IOptionsMonitor<EposSettings> options, ILogger<EposCheckResponseConsumer> logger)
        {
            this.eposClientService = eposClientService;
            this.cache = cache;
            this.options = options.CurrentValue;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<IEposCheckMessage> context)
        {
            DateTime? lastRun;
            bool runNow = false;
            lock (_lock)
            {
                if (this.cache.GetObjectAsync<bool>(EposCheckResponseRunningKey).Result)
                {
                    return;
                }
                lastRun = this.cache.GetObjectAsync<DateTime?>(EposCheckResponseConsumerLockCacheKey).Result;
                DateTime now = DateTime.Now;
                if (!lastRun.HasValue)
                {
                    runNow = true;
                }
                else if ((now - lastRun.Value).TotalSeconds > this.options.EposDelayCheckResponseSecs)
                {
                    runNow = true;
                }

                if (runNow)
                {
                    this.cache.SetObjectAsync(EposCheckResponseRunningKey, true).Wait();
                    this.logger.LogDebug($"Make check to epos: {context.Message.CorrelationId}");
                    this.cache.SetObjectAsync(EposCheckResponseConsumerLockCacheKey, now).Wait();
                }
            }

            if (runNow)
            {
                try
                {
                    var res = await this.eposClientService.CheckForResponse();

                    if (res != null && res.Xml != null && res.Xml.Length > 0)
                    {
                        List<string> respIds = new List<string>();

                        var doc = XDocument.Load(res.Xml);
                        var responses = doc.ChunkDocument();

                        foreach (var resp in responses)
                        {
                            string orderId = resp.GetOrderIdFromDocument();

                            if (orderId != null)
                            {
                                Guid responseCorrelationId = await cache.HashGetAsync<Guid>(EposStateMachine.OrderToCorrelationMapHashKey, orderId);
                                if (responseCorrelationId != Guid.Empty)
                                {
                                    EposState sagaState = await this.cache.GetObjectAsync<EposState>(responseCorrelationId.ToString());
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

                                    await cache.HashDeleteAsync(EposStateMachine.OrderToCorrelationMapHashKey, orderId);
                                }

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
                finally
                {
                    await this.cache.SetObjectAsync(EposCheckResponseRunningKey, false);
                }
            }
        }
    }
}
