namespace Light.Easy.Cable.BusinessLogic
{
    using System.Security.Principal;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Store.Web;

    public class PortfolioService : IPortfolioService
    {
        // not used
        readonly IStoreWebService storeWebService;

        public PortfolioService(IStoreWebService storeWebService)
        {
            this.storeWebService = storeWebService;
        }

        public BrandDTO Prepare(IPrincipal principal)
        {
            var brandResponse = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

            this.Apply(brandResponse);

            return brandResponse;
        }

        public BrandDTO Apply(BrandDTO portfolio)
        {
            return portfolio;
        }
    }
}
