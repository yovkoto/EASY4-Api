namespace Light.Easy.Epos.Web.Messaging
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

    public class EposCheckResponseConsumer : IConsumer<IEposCheckResponseMessage>
    {
        private readonly IEposClientService eposClientService;
        private readonly ICache cache;
        const string EposCheckResponseConsumerLock = "EposCheckResponseConsumerLock";

        public EposCheckResponseConsumer(IEposClientService eposClientService, ICache cache)
        {
            this.eposClientService = eposClientService;
            this.cache = cache;
        }

        public async Task Consume(ConsumeContext<IEposCheckResponseMessage> context)
        {
            try
            {
                // await Task.Delay(15_000); // for test multiple responses at once
                bool isLocked = this.cache.GetObject<bool>(EposCheckResponseConsumerLock);
                if (!isLocked)
                {
                    await this.cache.SetObjectAsync(EposCheckResponseConsumerLock, true);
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
                                var ms = new MemoryStream();
                                resp.Save(ms);
                                ms.Position = 0;

                                await context.Publish<IEposResponseMessage>(new
                                {
                                    IsOkey = !resp.ElementExistsAny("responses", "error"),
                                    OrderId = orderId,
                                    IsPdf = res.IsPdf,
                                    Xml = ms
                                });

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
                await this.cache.RemoveAsync(EposCheckResponseConsumerLock);
            }
        }
    }
}
