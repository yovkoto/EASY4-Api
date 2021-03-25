namespace Light.Easy.Web.Cable.BusinessLogic
{
    using System.Security.Principal;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Store.Web;

    public class PortfolioService : IPortfolioService
    {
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
