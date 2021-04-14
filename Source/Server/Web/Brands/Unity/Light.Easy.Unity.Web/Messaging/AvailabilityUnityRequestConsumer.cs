namespace Light.Easy.Unity.Web.Messaging
{
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Unity.BusinessLogic.Abstractions;
    using Light.Easy.Unity.Domain;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public class AvailabilityUnityRequestConsumer : IConsumer<IAvailabilityUnityRequest>
    {
        private readonly IAvailabilityService availabilityService;
        private readonly IBus bus;
        private readonly ILogger<AvailabilityUnityRequestConsumer> logger;

        public AvailabilityUnityRequestConsumer(IAvailabilityService availabilityService, IBus bus, ILogger<AvailabilityUnityRequestConsumer> logger)
        {
            this.availabilityService = availabilityService;
            this.bus = bus;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<IAvailabilityUnityRequest> context)
        {
            this.logger.LogInformation("AvailabilityUnityRequestConsumer start");

            var data = await this.availabilityService.GetAvailabilityAsync(context.Message.City, context.Message.Zip, context.Message.Street);

            await this.bus.Publish<IAvailibilityDone>(new { Data = data, context.Message.CorrelationId });
        }
    }
}
