namespace Light.Easy.Cable.Web.Messaging
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Cable.Domain.Request;
    using MassTransit;
    using System.Threading.Tasks;

    public class AvailabilityCableRequestConsumer : IConsumer<IAvailabilityCableRequest>
    {
        private readonly ICableService cableService;
        private readonly IBus bus;

        public AvailabilityCableRequestConsumer(ICableService cableService, IBus bus)
        {
            this.cableService = cableService;
            this.bus = bus;
        }

        public async Task Consume(ConsumeContext<IAvailabilityCableRequest> context)
        {
            // var data = await this.cableService.GetAddress(context.Message.City, context.Message.Zip, context.Message.Street); TODO

            await this.bus.Publish<IAvailibilityDone>(new { Data = new AvailabilityBrand(), context.Message.CorrelationId }); // TODO
        }
    }
}
