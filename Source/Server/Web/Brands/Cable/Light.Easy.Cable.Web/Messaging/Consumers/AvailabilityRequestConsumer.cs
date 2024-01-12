namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Gateway.Domain.Address.Messages;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;

    public class AvailabilityRequestConsumer : IConsumer<AvailabilityRequest>
    {
        private readonly ICableService cableService;

        private readonly IBus bus;

        public AvailabilityRequestConsumer(ICableService cableService, IBus bus)
        {
            this.cableService = cableService;

            this.bus = bus;
        }

        public async Task Consume(ConsumeContext<AvailabilityRequest> context)
        {
            AvailabilityBrand result = new AvailabilityBrand(BrandKeys.Cable2)
            {
                CorrelationId = context.Message.CorrelationId,
            };

            try
            {
                var temp = this.cableService.AvailabilityGetSync(context.Message.Address.AddressId);

                // todo: (2024-01-10) sm: assign with check if there is an error.
                result.Products = temp.Products;
            }
            catch (System.Exception ex)
            {
                result.Error = new Easy.Domain.Shared.Error.EasyException(ErrorCodes.Internal.AvailabilityFailed, ex);
            }

            await this.bus.Publish(result);
        }
    }
}
