namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using MassTransit;
    using System.Net.Http;

    public class LegacyService : BaseService, ILegacyService
    {
        public LegacyService(
            IBrandApiService brandApiService,
            ICache cache,
            IBus bus) : base(brandApiService, null, cache, bus)
        {
        }

        public ImeiRegister ImeiRegister(OperationContext operation)
        {
            var api = this.brandApiService
               .Run<ImeiRegisterResponse, ImeiRegister>(
                   this.PrepareRequest(new ImeiRegisterRequest(operation)));

            return api.Data;
        }

        public TerminateContractGet TerminateContractGet(OperationContext operation, AuthToken token)
        {
            var api = this.brandApiService
               .Run<TerminateContractGetResponse, TerminateContractGet>(
                   this.PrepareRequest(new TerminateContractRequest(operation, HttpMethod.Get)));

            return api.Data;
        }

        public RevokeRenewContract RevokeRenewContract(OperationContext operation, AuthToken token)
        {
            var api = this.brandApiService
               .Run<RevokeRenewContractResponse, RevokeRenewContract>(
                   this.PrepareRequest(new RevokeRenewContractRequest(operation, HttpMethod.Get)));

            return api.Data;
        }

        public CancelChangeTariff CancelChangeTariff(OperationContext operation, AuthToken token)
        {
            var api = this.brandApiService
                .Run<CancelChangeTariffResponse, CancelChangeTariff>(
                this.PrepareRequest(new CancelChangeTariffRequest(operation, HttpMethod.Get)));

            return api.Data;
        }

        public TerminateContractPut TerminateContractPut(OperationContext operation)
        {
            var api = this.brandApiService
              .Run<TerminateContractPutResponse, TerminateContractPut>(
                  this.PrepareRequest(new TerminateContractRequest(operation, HttpMethod.Put)));

            return api.Data;
        }

        public RevokeRenewContract RevokeRenewContractPut(OperationContext operation)
        {
            var api = this.brandApiService
               .Run<RevokeRenewContractResponse, RevokeRenewContract>(
                   this.PrepareRequest(new RevokeRenewContractRequest(operation, HttpMethod.Put)));

            return api.Data;
        }

        public CancelChangeTariff CancelChangeTariffPut(OperationContext operation)
        {
            var api = this.brandApiService
                .Run<CancelChangeTariffResponse, CancelChangeTariff>(
                this.PrepareRequest(new CancelChangeTariffRequest(operation, HttpMethod.Put)));

            return api.Data;
        }
    }
}
