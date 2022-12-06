namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using GreenPipes;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Messaging.Messages;
    using Light.Easy.Domain.Shared.Models;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using System.Threading.Tasks;

    public class ValidateAddressRequestConsumerDefinition : MassTransit.Definition.ConsumerDefinition<ValidateAddressRequestConsumer>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;
        const int ThreadsCount = 1;

        public ValidateAddressRequestConsumerDefinition()
        {
            // override the default endpoint name, for whatever reason
            EndpointName = "validate-address-cable";

            // limit the number of messages consumed concurrently
            // this applies to the consumer only, not the endpoint; needs to be > 0
            ConcurrentMessageLimit = ThreadsCount;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<ValidateAddressRequestConsumer> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class ValidateAddressRequestConsumer : IConsumer<IValidateAddressRequest>
    {
        private readonly ICableService cableService;

        public ValidateAddressRequestConsumer(ICableService cableService)
        {
            this.cableService = cableService;
        }

        public async Task Consume(ConsumeContext<IValidateAddressRequest> context)
        {
            var oc = new OperationContextTyped<Address>
            {
                model = context.Message.Address
            };

            var res = this.cableService.GetAddress(oc);

            var addrResp = new AddressResponse()
            {
                City = res.serviceAddresses[0].City,
                Zip = res.serviceAddresses[0].Zip,
                Zipcode = res.serviceAddresses[0].Zipcode,
                Street = res.serviceAddresses[0].Street,
                HouseNumber = res.serviceAddresses[0].HouseNumber,
                HouseNumberExtra = res.serviceAddresses[0].HouseNumberExtra,
                Nr = res.serviceAddresses[0].Nr,
                Nre = res.serviceAddresses[0].Nre,
                District = res.serviceAddresses[0].District,
                Id = res.serviceAddresses[0].addressId,
            };

            var addrReq = context.Message.Address;
            if (addrReq.City != addrResp.City || addrReq.Zip != addrResp.Zipcode
                || addrReq.Street != addrResp.Street
                || addrReq.HouseNumber != $"{addrResp.HouseNumber}{addrResp.HouseNumberExtra}")
            {
                addrResp.IsCorrected = true;
            }

            await context.RespondAsync<IValidateAddressResponse>(new
            {
                context.Message.Index,
                context.Message.CorrelationId,
                Address = addrResp
            });
        }
    }
}
