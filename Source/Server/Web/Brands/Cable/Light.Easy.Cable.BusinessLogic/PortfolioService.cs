namespace Light.Easy.Cable.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Store.Web;
    using System.Security.Principal;

    public class PortfolioService : IPortfolioService
    {
        // not used
        private readonly IStoreWebService storeWebService;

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

        public BrandDTO Apply(BrandDTO portfolio) => portfolio;
    }
}
