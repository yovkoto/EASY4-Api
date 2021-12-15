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

    public class EposCheckResponseConsumer : IConsumer<IEposCheckMessage>
    {
        private readonly IEposClientService eposClientService;
        private readonly ICache cache;
        const string EposCheckResponseConsumerLock = "EposCheckResponseConsumerLock";

        static object _lock = new object();

        public EposCheckResponseConsumer(IEposClientService eposClientService, ICache cache)
        {
            this.eposClientService = eposClientService;
            this.cache = cache;
        }

        public async Task Consume(ConsumeContext<IEposCheckMessage> context)
        {
            try
            {
                bool isLocked;
                lock (_lock)
                {
                    isLocked = this.cache.GetObjectAsync<bool>(EposCheckResponseConsumerLock).Result;
                    if (!isLocked)
                    {
                        this.cache.SetObjectAsync(EposCheckResponseConsumerLock, true).Wait();
                    }
                }

                if (!isLocked)
                {
                    var res = await this.eposClientService.CheckForResponse();

                    if (res != null)
                    {
                        List<string> respIds = new List<string>();

                        var doc = XDocument.Load(res.Xml);
                        var responses = doc.ChunkDocument(1, "responses");
                        foreach (var resp in responses)
                        {
                            string orderId = resp.GetOrderIdFromDocument("responses");
                            if (orderId != null)
                            {
                                Guid responseCorrelationId = await cache.HashGetAsync<Guid>(EposStateMachine.OrderToCorrelationMapHashKey, orderId);
                                if (responseCorrelationId != Guid.Empty)
                                {
                                    EposState sagaState = await this.cache.GetObjectAsync<EposState>(responseCorrelationId.ToString());
                                    if (sagaState != null)
                                    {
                                        sagaState.IsOkey = !resp.ElementExistsAny("responses", "error");
                                        sagaState.IsPdf = res.IsPdf;

                                        using var ms = new MemoryStream();
                                        resp.Save(ms);
                                        sagaState.XmlResponseBytes = ms.ToArray();

                                        await cache.SetObjectAsync(responseCorrelationId.ToString(), sagaState);

                                        //await context.Publish<IEposResponseMessage>(new
                                        //{
                                        //    CorrelationId = responseCorrelationId
                                        //});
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
            finally
            {
                lock (_lock)
                {
                    this.cache.SetObjectAsync(EposCheckResponseConsumerLock, false).Wait();
                }
            }
        }
    }
}
