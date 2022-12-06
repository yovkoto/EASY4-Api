namespace Light.Easy.Web.Otelo.Messaging.Consumers
{
    using GreenPipes;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Messaging.Messages;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class ValidateAddressRequestConsumerDefinition : MassTransit.Definition.ConsumerDefinition<ValidateAddressRequestConsumer>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;
        const int ThreadsCount = 4;

        public ValidateAddressRequestConsumerDefinition()
        {
            // override the default endpoint name, for whatever reason
            EndpointName = "validate-address-otelo";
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
        private readonly IBrandContainerService oteloBrandService;

        public ValidateAddressRequestConsumer(IBrandContainerService oteloBrandService)
        {
            this.oteloBrandService = oteloBrandService;
        }

        public async Task Consume(ConsumeContext<ValidateAddressRequest> context)
        {
            AddressResponse addrResp;
            try
            {
                var addrReq = context.Message.Address;
                var oc = new OperationContextTyped<Domain.Model.Validation.Address>
                {
                    Model = new Domain.Model.Validation.Address()
                    {
                        Firstname = context.Message.Firstname,
                        Surname = context.Message.Surname,
                        BirthDate = context.Message.BirthDate,
                        Gender = context.Message.Gender == EGenderOtelo.FEMALE ? Domain.Model.Customer.EGender.FEMALE : Domain.Model.Customer.EGender.MALE,
                        AcademicTitle = context.Message.AcademicTitle,
                        Market = context.Message.Market,
                        TariffIdentifier = context.Message.TariffIdentifier,
                        RetailerId = context.Message.RetailerId,
                        Type = context.Message.Type == EPersonTypeValidation.BILLING ? Domain.Model.Validation.EPersonTypeValidation.BILLING : Domain.Model.Validation.EPersonTypeValidation.DELIVERY,

                        AddressModel = new Domain.Model.Base.Address()
                        {
                            City = addrReq.City,
                            Zip = addrReq.Zip,
                            Street = addrReq.Street,
                            Nr = addrReq.Nr,
                            Supplement = addrReq.Nre // TODO: is it correct like this here ?
                        }
                    }
                };
                var res = await ((OteloBrandService)this.oteloBrandService).ValidateAddressAsync(oc);

                if (res == null || res.AddressModel == null)
                {
                    throw new System.Exception("Address not found");
                }

                if (res.Error != null)
                {
                    throw new System.Exception(res.Error.ToString());
                }

                addrResp = new AddressResponse()
                {
                    City = res.AddressModel.City,
                    Zip = res.AddressModel.Zip,
                    Street = res.AddressModel.Street,
                    HouseNumber = res.AddressModel.Nr,
                    HouseNumberExtra = res.AddressModel.Supplement,
                    Nr = res.AddressModel.Nr,
                    Nre = res.AddressModel.Supplement
                };

                if (addrReq.City != addrResp.City || addrReq.Zip != addrResp.Zip
                    || addrReq.Street != addrResp.Street
                    || addrReq.HouseNumber != $"{addrResp.HouseNumber}{addrResp.HouseNumberExtra}")
                {
                    addrResp.IsCorrected = true;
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
