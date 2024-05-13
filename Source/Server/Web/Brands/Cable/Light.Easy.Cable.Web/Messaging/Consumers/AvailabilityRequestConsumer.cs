namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Models.CheckAvailability;
    using Light.Easy.Gateway.Domain.Address.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

    public class AvailabilityRequestConsumer : RequestConsumerBase<AvailabilityRequestHook>, IConsumer<AvailabilityRequestHook>
    {
        private readonly ICableService cableService;

        private readonly IBus bus;

        private readonly ILogger logger;

        public AvailabilityRequestConsumer(ILogger<AvailabilityRequestConsumer> logger, ICableService cableService, IBus bus)
            : base(logger)
        {
            this.cableService = cableService;

            this.bus = bus;

            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<AvailabilityRequestHook> context)
        {
            this.Log(context);

            AvailabilityBrand result = new AvailabilityBrand(BrandKeys.Cable2)
            {
                CorrelationId = context.Message.CorrelationId,
            };

            try
            {
                // 2024-05-13 sm: auto get service address.
                if (string.IsNullOrEmpty(context.Message.Address.AddressId))
                {
                    var serviceAddress = this.cableService.GetAddress(new Easy.Domain.Security.OperationContextTyped<Easy.Domain.Shared.Models.Address>()
                    {
                        Reaction = new Easy.Domain.Security.OperationReaction()
                        {
                            Type= Easy.Domain.Security.EOperationResponse.Return
                        },
                        Model = context.Message.Address
                    });

                    if (serviceAddress.Items != null && serviceAddress.Items.Count > 0)
                    {
                        context.Message.Address.AddressId = serviceAddress.Items[0].AddressId;
                    }
                }

                var temp = this.cableService.AvailabilityGetSync(context.Message.Address.AddressId);

                // todo: (2024-01-10) sm: assign with check if there is an error.
                result.Products = temp.Products;
            }
            catch (System.Exception ex)
            {
                result.Error = new Easy.Domain.Shared.Error.EasyException(ErrorCodes.Internal.AvailabilityFailed, ex).ToApiError();
            }

            await this.bus.Publish(result);
        }
    }
}
