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
        private readonly IMapper mapper;
        private readonly IBus bus;

        public AvailabilityUnityRequestConsumer(IAvailabilityService availabilityService, IMapper mapper, IBus bus)
        {
            this.availabilityService = availabilityService;
            this.mapper = mapper;
            this.bus = bus;
        }

        public async Task Consume(ConsumeContext<IAvailabilityUnityRequest> context)
        {
            var avail = await this.availabilityService.GetAvailabilityAsync(context.Message.City, context.Message.Zip, context.Message.Street);
            var data = this.mapper.Map<AvailabilityBrand>(avail);
            await this.bus.Publish<IAvailibilityDone>(new { Data = data });
        }
    }
}
