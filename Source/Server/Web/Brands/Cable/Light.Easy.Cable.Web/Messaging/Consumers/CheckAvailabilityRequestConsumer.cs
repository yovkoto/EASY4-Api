namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using System.Threading.Tasks;
    using AutoMapper;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Gateway.Domain.Address.Messages;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;

    public class CheckAvailabilityRequestConsumer : IConsumer<KabelAvailabilityRequestSAGA>
    {
        private readonly ICableService cableService;
        private readonly IBus bus;
        private readonly IMapper mapper;

        public CheckAvailabilityRequestConsumer(ICableService cableService, IBus bus, IMapper mapper)
        {
            this.cableService = cableService;
            this.bus = bus;
            this.mapper = mapper;
        }

        public async Task Consume(ConsumeContext<KabelAvailabilityRequestSAGA> context)
        {
            var res = this.cableService.AvailabilityGetSync(context.Message.AddressId);
            res.Brands[0].Key = BrandKeys.Cable;
            var message = new AvailabilityGetSingleResponse()
            {
                CorrelationId = context.Message.CorrelationId,
                Microservice = BrandKeys.Cable,
                ResponseData = res.Brands[0]
            };

            await this.bus.Publish(message);
        }
    }
}
