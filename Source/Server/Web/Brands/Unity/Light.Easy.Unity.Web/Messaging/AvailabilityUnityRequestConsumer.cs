namespace Light.Easy.Unity.Web.Messaging
{
    using AutoMapper;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Unity.BusinessLogic.Abstractions;
    using Light.Easy.Unity.Domain;
    using MassTransit;
    using System.Threading.Tasks;

    public class AvailabilityUnityRequestConsumer : IConsumer<IAvailabilityUnityRequest>
    {
        private readonly IAvailabilityService availabilityService;
        private readonly IBus bus;

        public AvailabilityUnityRequestConsumer(IAvailabilityService availabilityService, IBus bus)
        {
            this.availabilityService = availabilityService;
            this.bus = bus;
        }

        public async Task Consume(ConsumeContext<IAvailabilityUnityRequest> context)
        {
            var data = await this.availabilityService.GetAvailabilityAsync(context.Message.City, context.Message.Zip, context.Message.Street);
            // await Task.Delay(50 * 1000); // TODO
            await this.bus.Publish<IAvailibilityDone>(new { Data = data, context.Message.CorrelationId });
        }
    }
}
