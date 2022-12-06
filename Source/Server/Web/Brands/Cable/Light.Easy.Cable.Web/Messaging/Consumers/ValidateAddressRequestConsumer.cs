namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using GreenPipes;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Messaging.Messages;
    using Light.Easy.Domain.Shared.Models;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using System.Collections.Generic;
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
            AddressResponse addrResp = null;
            try
            {
                var oc = new OperationContextTyped<Address>
                {
                    model = context.Message.Address
                };
                var res = this.cableService.GetAddress(oc);

                if (res.Error != null)
                {
                    throw new System.Exception(res.Error.ToString());
                }

                if (res.serviceAddresses == null || res.serviceAddresses.Count == 0)
                {
                    throw new System.Exception("Address not found");
                }

                if (res.serviceAddresses.Count > 1)
                {
                    var childs = new List<Address>(res.serviceAddresses.Count);
                    for (int i = 0; i < res.serviceAddresses.Count; i++)
                    {
                        childs.Add(new AddressResponse()
                        {
                            City = res.serviceAddresses[i].City,
                            Zip = res.serviceAddresses[i].Zipcode,
                            Street = res.serviceAddresses[i].Street,
                            HouseNumber = res.serviceAddresses[i].HouseNumber,
                            HouseNumberExtra = res.serviceAddresses[i].HouseNumberExtra,
                            Nr = res.serviceAddresses[i].HouseNumber,
                            Nre = res.serviceAddresses[i].HouseNumberExtra,
                            District = res.serviceAddresses[i].District,
                            Id = res.serviceAddresses[i].addressId,
                        });
                    }
                    addrResp = new AddressResponse() { Childs = childs };
                }
                else
                {
                    addrResp = new AddressResponse()
                    {
                        City = res.serviceAddresses[0].City,
                        Zip = res.serviceAddresses[0].Zipcode,
                        Street = res.serviceAddresses[0].Street,
                        HouseNumber = res.serviceAddresses[0].HouseNumber,
                        HouseNumberExtra = res.serviceAddresses[0].HouseNumberExtra,
                        Nr = res.serviceAddresses[0].HouseNumber,
                        Nre = res.serviceAddresses[0].HouseNumberExtra,
                        District = res.serviceAddresses[0].District,
                        Id = res.serviceAddresses[0].addressId,
                    };

                    var addrReq = context.Message.Address;

                    if (addrReq.City != addrResp.City || addrReq.Zip != addrResp.Zip
                        || addrReq.Street != addrResp.Street
                        || addrReq.HouseNumber != $"{addrResp.HouseNumber}{addrResp.HouseNumberExtra}")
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
