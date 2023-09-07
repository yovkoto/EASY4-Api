namespace Light.Easy.Web.Otelo.Messaging.Consumers
{
    using System.Threading.Tasks;
    using GreenPipes;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Messaging.Messages;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using static Light.Easy.Domain.Common.Constants;

    public class ValidateAddressRequestConsumerDefinition : MassTransit.Definition.ConsumerDefinition<ValidateAddressRequestConsumer>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;
        const int ThreadsCount = 3;

        public ValidateAddressRequestConsumerDefinition()
        {
            // override the default endpoint name, for whatever reason
            this.EndpointName = "validate-address-otelo";

            // limit the number of messages consumed concurrently
            // this applies to the consumer only, not the endpoint; needs to be > 0
            this.ConcurrentMessageLimit = ThreadsCount;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<ValidateAddressRequestConsumer> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class ValidateAddressRequestConsumer : IConsumer<ValidateAddressRequest>
    {
        const string MAGMA_ERR_CODE_CORRECTED = "204";
        const string ADDRESS_BLACKLISTED = "211";

        private readonly IBrandContainerService oteloBrandService;

        public ValidateAddressRequestConsumer(IBrandContainerService oteloBrandService)
        {
            this.oteloBrandService = oteloBrandService;
        }

        public async Task Consume(ConsumeContext<ValidateAddressRequest> context)
        {
            AddressResponse addrResp = null;
            try
            {
                var addrReq = context.Message.Address;
                var oc = new OperationContextTyped<Domain.Model.Validation.Address>
                {
                    model = new Domain.Model.Validation.Address()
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

                if (res == null) // its valid address with no correction
                {
                    addrResp = new AddressResponse()
                    {
                        Id = addrReq.Id,
                        City = addrReq.City,
                        Zip = addrReq.Zip,
                        Street = addrReq.Street,
                        Nr = addrReq.Nr,
                        HouseNumber = addrReq.Nr,
                        Nre = addrReq.Nre,
                        HouseNumberExtra = addrReq.Nre
                    };
                }
                else if (res.Error != null && res.Error.ApiError != null)
                {
                    var apiError = res.Error.ApiError as Domain.Api.ApiErrorOtelo;

                    if (apiError != null)
                    {
                        if (apiError.Detail.Code == MAGMA_ERR_CODE_CORRECTED) // corrected address
                        {
                            var correctedAddr = apiError.Detail.Address;
                            addrResp = new AddressResponse()
                            {
                                Id = addrReq.Id,
                                City = correctedAddr.City,
                                Zip = correctedAddr.Zip,
                                Street = correctedAddr.Street,
                                HouseNumber = correctedAddr.Nr,
                                HouseNumberExtra = correctedAddr.Supplement,
                                Nr = correctedAddr.Nr,
                                Nre = correctedAddr.Supplement,
                                Corrected = true
                            };
                        }
                        else if (apiError.Detail.Code == ADDRESS_BLACKLISTED)
                        {
                            throw new EasyException(ErrorCodes.Container.Otelo.OteloAddressBlacklisted);
                        }
                        else
                        {
                            throw new EasyException(ErrorCodes.Container.Otelo.OteloValidateAddressFailed);
                        }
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

            if (addrResp != null)
            {
                addrResp.Brand = ContainerContext.Current.Configuration.AppKey;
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
