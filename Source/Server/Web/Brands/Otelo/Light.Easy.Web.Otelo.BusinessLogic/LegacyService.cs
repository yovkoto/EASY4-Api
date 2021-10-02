namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using MassTransit;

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
    }
}
