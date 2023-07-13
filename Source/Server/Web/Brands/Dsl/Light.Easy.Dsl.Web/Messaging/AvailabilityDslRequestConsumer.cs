namespace Light.Easy.Dsl.Web.Messaging
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Dsl.Domain;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class AvailabilityDslRequestConsumer : IConsumer<IAvailabilityDslRequest>
    {
        private readonly IAvailabilityService availabilityService;
        private readonly IBus bus;
        private readonly ILogger<AvailabilityDslRequestConsumer> logger;

        public AvailabilityDslRequestConsumer(IAvailabilityService availabilityService, IBus bus, ILogger<AvailabilityDslRequestConsumer> logger)
        {
            this.availabilityService = availabilityService;
            this.bus = bus;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<IAvailabilityDslRequest> context)
        {
            this.logger.LogInformation($"Consuming {nameof(IAvailabilityDslRequest)} in {nameof(AvailabilityDslRequestConsumer)}");
            var data = await this.availabilityService.GetAvailabilityAsync(context.Message.City, context.Message.Zip, context.Message.Street);
            await this.bus.Publish<IAvailibilityDone>(new { Data = data, context.Message.CorrelationId });
        }
    }
}
