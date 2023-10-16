namespace Light.Easy.Web.Vf.BusinessLogic
{
    using System.Security.Principal;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Store.Web;

    public class PortfolioService : IPortfolioService
    {
        private readonly IStoreWebService storeWebService;
        private readonly IBrandApiService brandApiService;

        public PortfolioService(
            IStoreWebService storeWebService,
            IBrandApiService brandApiService)
        {
            this.storeWebService = storeWebService;
            this.brandApiService = brandApiService;
        }   

        public BrandDTO Prepare(IPrincipal principal)
        {
            BrandDTO brandResponse = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

            this.Apply(brandResponse);

            return brandResponse;
        }

        public BrandDTO Apply(BrandDTO portfolio) => portfolio;
    }
}
