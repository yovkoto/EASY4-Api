namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Domain.Shared.Messaging.Messages;
    using Light.Easy.Domain.Shared.Models;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;

    public class ValidateAddressRequestConsumerDefinition : BaseConsumerDefinition<ValidateAddressRequestConsumer>
    {
        public ValidateAddressRequestConsumerDefinition()
            : base("validate-address-cable")
        {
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
                    Model = context.Message.Address
                };

                var res = this.cableService.GetAddress(oc);

                if (res.Error != null)
                {
                    throw new EasyException(ErrorCodes.Container.Cable.CableValidateAddressFailed, res.Error.ToString());
                }

                if (res.Items == null || res.Items.Count == 0)
                {
                    throw new EasyException(ErrorCodes.Container.Cable.CableValidateAddressFailed);
                }

                if (res.Items.Count > 1)
                {
                    var childs = new List<Address>(res.Items.Count);
                    for (int i = 0; i < res.Items.Count; i++)
                    {
                        childs.Add(new AddressResponse()
                        {
                            Id = oc.GetModel().Id,
                            City = res.Items[i].City,
                            Zip = res.Items[i].Zipcode,
                            Street = res.Items[i].Street,
                            Nr = res.Items[i].HouseNumber,
                            Nre = res.Items[i].HouseNumberExtra,
                            District = res.Items[i].District,
                            AddressId = res.Items[i].AddressId,
                        });
                    }

                    addrResp = MappingProfile.MapperInstance.Map<Address, AddressResponse>(context.Message.Address);

                    addrResp.Childs = childs;
                }
                else
                {
                    addrResp = new AddressResponse()
                    {
                        Id = oc.GetModel().Id,
                        City = res.Items[0].City,
                        Zip = res.Items[0].Zipcode,
                        Street = res.Items[0].Street,
                        Nr = res.Items[0].HouseNumber,
                        Nre = res.Items[0].HouseNumberExtra,
                        District = res.Items[0].District,
                        AddressId = res.Items[0].AddressId,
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
