namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using AutoMapper;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Domain.Messaging.Responses;
    using MassTransit;
    using System.Threading.Tasks;

    public class AvailabilityCableRequestConsumer : IConsumer<IAvailabilityCableRequest>
    {
        private readonly ICableService cableService;
        private readonly IBus bus;
        private readonly IMapper mapper;

        public AvailabilityCableRequestConsumer(ICableService cableService, IBus bus, IMapper mapper)
        {
            this.cableService = cableService;
            this.bus = bus;
            this.mapper = mapper;
        }

        public async Task Consume(ConsumeContext<IAvailabilityCableRequest> context)
        {
            var res = this.cableService.GetAddress(new Easy.Domain.Security.OperationContextTyped<Easy.Domain.Shared.Models.Address>()
            {
                Model = new Easy.Domain.Shared.Models.Address()
                {
                    City = context.Message.City,
                    Zip = context.Message.Zip,
                    Street = context.Message.Street
                }
            });

            var data = this.mapper.Map<AvailabilityBrand>(res);

            await this.bus.Publish<AvailabilityBrand>(new { Data = data, context.Message.CorrelationId });
        }
    }
}
