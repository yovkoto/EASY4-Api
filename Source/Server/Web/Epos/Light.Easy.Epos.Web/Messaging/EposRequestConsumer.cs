namespace Light.Easy.Epos.Web.Messaging
{
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using System.IO;
    using System.Threading.Tasks;

    public class EposRequestConsumer : IConsumer<IEposRequest>
    {
        private readonly IEposClientService eposClientService;

        public EposRequestConsumer(IEposClientService eposClientService)
        {
            this.eposClientService = eposClientService;
        }

        public async Task Consume(ConsumeContext<IEposRequest> context)
        {
            Stream res = await this.eposClientService.MakeRequest(await context.Message.XmlStream.Value, context.Message.Settings);

            // TODO split xml by responseid cause we have multiple responses in one file

            await context.RespondAsync<IEposResponse>(new { XmlStream = res, context.Message.OrderId });
        }
    }
}
