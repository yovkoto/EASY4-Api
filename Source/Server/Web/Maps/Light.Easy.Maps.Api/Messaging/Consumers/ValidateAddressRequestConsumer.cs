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
            AddressResponse addrResp = null;
            try
            {
                var reqAddress = context.Message.Address;

                var res = await this.placeSearchService.FindAddress(new Domain.Messaging.AutocompleteRequest()
                {
                    SearchedAddress = $"{reqAddress.Street} {reqAddress.Nr}{reqAddress.Nre}, {reqAddress.Zip} {reqAddress.City}"
                });

                if (!res.IsFound)
                {
                    throw new EasyException(ErrorCodes.Container.Maps.MapsValidateAddressFailed, "Address not found");
                }

                if (res.FormattedAddresses == null || res.FormattedAddresses.Length == 0)
                {
                    throw new EasyException(ErrorCodes.Container.Maps.MapsValidateAddressFailed);
                }

                if (res.FormattedAddresses.Length > 1)
                {
                    var childs = new List<Address>(res.FormattedAddresses.Length);
                    for (int i = 0; i < res.FormattedAddresses.Length; i++)
                    {
                        string[] splitted = res.FormattedAddresses[i].Split(new char[] { ' ' });
                        childs.Add(new AddressResponse()
                        {
                            // TODO: map the addr response from Google
                            City = splitted[0],
                            Zip = splitted[1],
                            Street = splitted[1],
                            Nr = splitted[1],
                            Nre = splitted[1],
                            District = splitted[1],
                            Id = splitted[1],
                        });
                    }
                    addrResp = new AddressResponse() { Childs = childs };
                }
                else
                {
                    string[] splitted = res.FormattedAddresses[0].Split(new char[] { ' ' });
                    addrResp = new AddressResponse()
                    {
                        // TODO: map the addr response from Google
                        City = splitted[0],
                        Zip = splitted[1],
                        //Street = res.serviceAddresses[0].Street,
                        //Nr = res.serviceAddresses[0].HouseNumber,
                        //Nre = res.serviceAddresses[0].HouseNumberExtra,
                        //District = res.serviceAddresses[0].District,
                        //Id = res.serviceAddresses[0].addressId,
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
