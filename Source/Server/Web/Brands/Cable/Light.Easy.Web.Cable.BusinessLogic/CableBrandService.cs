namespace Light.Easy.Web.Cable.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Cable.Domain.Model;
    using Light.Easy.Web.Cable.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;

    public class CableBrandService : IBrandContainerService
    {
        readonly IBrandApiService brandApiService;
        readonly IStoreWebService storeWebService;
        readonly ICache cache;

        public CableBrandService(
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            ICache cache)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.cache = cache;
        }

        public BrandDTO GetPortfolio(OperationContext context)
        {
            var prodEpm = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

            var prod = this.brandApiService.Run<PortfolioResponse, PortfolioRoot>(this.PrepareRequest(new PortfolioRequest() { operation = context }));

            return prodEpm;
        }

        /// <summary>
        /// Dummy method for further development
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        IApiRequest PrepareRequest(IApiRequest request)
        {
            return request;
        }
    }
}
