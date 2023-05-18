namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using GreenPipes;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Messaging.Messages;
    using Light.Easy.Domain.Shared.Models;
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

    public class ValidateAddressRequestConsumer : IConsumer<ValidateAddressRequest>
    {
        private readonly ICableService cableService;

        public ValidateAddressRequestConsumer(ICableService cableService)
        {
            this.cableService = cableService;
        }

        public async Task Consume(ConsumeContext<ValidateAddressRequest> context)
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
                    throw new EasyException(ErrorCodes.Container.Cable.CableValidateAddressFailed, res.Error.ToString());
                }

                if (res.serviceAddresses == null || res.serviceAddresses.Count == 0)
                {
                    throw new EasyException(ErrorCodes.Container.Cable.CableValidateAddressFailed);
                }

                if (res.serviceAddresses.Count > 1)
                {
                    var childs = new List<Address>(res.serviceAddresses.Count);
                    for (int i = 0; i < res.serviceAddresses.Count; i++)
                    {
                        childs.Add(new AddressResponse()
                        {
                            Id = oc.model.Id,
                            City = res.serviceAddresses[i].City,
                            Zip = res.serviceAddresses[i].Zipcode,
                            Street = res.serviceAddresses[i].Street,
                            Nr = res.serviceAddresses[i].HouseNumber,
                            Nre = res.serviceAddresses[i].HouseNumberExtra,
                            District = res.serviceAddresses[i].District,
                            AddressId = res.serviceAddresses[i].AddressId,
                        });
                    }

                    addrResp = MappingProfile.MapperInstance.Map<Address, AddressResponse>(context.Message.Address);

                    addrResp.Childs = childs;
                }
                else
                {
                    addrResp = new AddressResponse()
                    {
                        Id = oc.model.Id,
                        City = res.serviceAddresses[0].City,
                        Zip = res.serviceAddresses[0].Zipcode,
                        Street = res.serviceAddresses[0].Street,
                        Nr = res.serviceAddresses[0].HouseNumber,
                        Nre = res.serviceAddresses[0].HouseNumberExtra,
                        District = res.serviceAddresses[0].District,
                        AddressId = res.serviceAddresses[0].AddressId,
                    };

                    var addrReq = context.Message.Address;

                    if (!string.IsNullOrEmpty(addrReq.Nre) && !string.IsNullOrEmpty(addrResp.Nre) && addrReq.Nre != addrResp.Nre)
                    {
                        addrResp.Corrected = true;
                    }

                    if (addrReq.City != addrResp.City || addrReq.Zip != addrResp.Zip
                        || addrReq.Street != addrResp.Street
                        || addrReq.Nr != addrResp.Nr)
                    {
                        addrResp.Corrected = true;
                    }
                }
            }
            catch (System.Exception ex)
            {
                addrResp = new AddressResponse()
                {
                    Id = context.Message.Address.Id,
                    ErrorText = ex.ToString()
                };
            }

            addrResp.Brand = ContainerContext.Current.Configuration.AppKey;

            await context.RespondAsync<IValidateAddressResponse>(new
            {
                context.Message.Index,
                context.Message.CorrelationId,
                Address = addrResp
            });
        }
    }
}
