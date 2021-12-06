namespace Light.Easy.Cable.Web.Messaging
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using MassTransit;
    using System.Threading.Tasks;

    public class ISendOrderDocumentsConsumer : IConsumer<ISendOrderDocumentsRequest>
    {
        private readonly ICableService cableService;

        public ISendOrderDocumentsConsumer(ICableService cableService)
        {
            this.cableService = cableService;
        }

        public async Task Consume(ConsumeContext<ISendOrderDocumentsRequest> context) => await this.cableService.InitiateAsync(context.Message.Context);
    }
}
