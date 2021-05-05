namespace Light.Easy.Epos.Web.Messaging
{
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using System.IO;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Domain.Xml.Extensions;

    public class EposCheckResponseConsumer : IConsumer<IEposCheckResponseMessage>
    {
        private readonly IEposClientService eposClientService;

        public EposCheckResponseConsumer(IEposClientService eposClientService)
        {
            this.eposClientService = eposClientService;
        }

        public async Task Consume(ConsumeContext<IEposCheckResponseMessage> context)
        {
            Stream res = await this.eposClientService.CheckForResponse();

            if (res != null)
            {
                var doc = XDocument.Load(res);
                var responses = doc.ChunkDocument(1, "responses");
                foreach (var resp in responses)
                {
                    string orderId = resp.GetOrderIdFromDocument("responses");
                    var ms = new MemoryStream();
                    resp.Save(ms);
                    ms.Position = 0;

                    await context.Publish<IEposResponseMessage>(new
                    {
                        IsOkey = !resp.ElementExistsAny("responses", "error"),
                        OrderId = orderId,
                        Xml = ms
                    });
                }
            }
        }
    }
}
