namespace Light.Easy.Maps.Api.Messaging.Consumers
{
    using GreenPipes;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Messaging.Messages;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Maps.BusinessLogic.Abstractions;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class ValidateAddressRequestConsumerDefinition : MassTransit.Definition.ConsumerDefinition<ValidateAddressRequestConsumer>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;
        const int ThreadsCount = 4;

        public ValidateAddressRequestConsumerDefinition()
        {
            // override the default endpoint name, for whatever reason
            EndpointName = "validate-address-google";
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

    public class ValidateAddressRequestConsumer : IConsumer<ValidateAddressRequest>
    {
        private readonly IPlaceSearchService placeSearchService;

        public ValidateAddressRequestConsumer(IPlaceSearchService placeSearchService)
        {
            this.placeSearchService = placeSearchService;
        }

        public async Task Consume(ConsumeContext<ValidateAddressRequest> context)
        {
            AddressResponse addrResp;
            try
            {
                var reqAddress = context.Message.Address;

                var res = await this.placeSearchService.FindAddress(new Domain.Messaging.AutocompleteRequest()
                {
                    SearchedAddress = $"{reqAddress.Street} {reqAddress.Nr}{reqAddress.Nre}, {reqAddress.Zip} {reqAddress.City}"
                });

                if (res == null)
                {
                    throw new EasyException(ErrorCodes.Container.Maps.MapsValidateAddressFailed, "Address not found");
                }

                if (res.Count > 1)
                {
                    addrResp = new AddressResponse() { Childs = res };
                }
                else
                {
                    addrResp = new AddressResponse()
                    {
                        City = res[0].City,
                        Zip = res[0].Zip,
                        Street = res[0].Street,
                        Nr = res[0].Nr,
                    };

                    var addrReq = context.Message.Address;

                    if (addrReq.City != addrResp.City
                        || addrReq.Zip != addrResp.Zip
                        || addrReq.Street != addrResp.Street
                        || addrReq.Nr != addrResp.Nr)
                    {
                        addrResp.IsCorrected = true;
                    }
                }
            }
            catch (System.Exception ex)
            {
                addrResp = new AddressResponse()
                {
                    ErrorText = ex.ToString()
                };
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
