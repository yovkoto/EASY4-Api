namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Security.Principal;

    public class PortfolioService : IPortfolioService
    {
        readonly IStoreWebService storeWebService;
        readonly IBrandApiService brandApiService;

        public PortfolioService(IStoreWebService storeWebService,
            IBrandApiService brandApiService)
        {
            this.storeWebService = storeWebService;
            this.brandApiService = brandApiService;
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

        public BookableProducts GetBookableProducts(OperationContext context)
        {
            var api = this.brandApiService.Run<BookableProductsResponse, BookableProducts>(new BookableProductsRequest(context));
            return api.Data;
        }

        public List<ProductDTO> GetBookableProductsTest(OperationContext context)
        {
            var api = this.brandApiService.Run<BookableProductsResponse, BookableProducts>(new BookableProductsRequest(context));
            
            var s = MappingProfile.MapperInstance
                        .Map(api.Data.Tariffs, new List<ProductDTO>());
            return s;
        }

        public PromotionList GetPromotions(OperationContext context)
        {
            var api = this.brandApiService.Run<PromotionsResponse, PromotionList>(new PromotionsRequest(context));

            return api.Data;
        }
    }
}
