namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;

    public class PortfolioController : EasyBaseController
    {
        IBrandContainerService brandService;
        private readonly ILogger<CustomerController> logger;
        private readonly BrandCache brandCache;

        public PortfolioController(IBrandContainerService brandService,
            ILogger<CustomerController> logger,
            BrandCache brandCache)
        {
            this.brandService = brandService;
            this.logger = logger;
            this.brandCache = brandCache;
        }

        [HttpGet]
        [Route("bookable-products")]
        public async Task<IActionResult> GetBookableProducts(OperationContextTyped<Portfolio> context, string market)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);

            var res = await ((OteloBrandService)this.brandService).GetBookableProductsAsync(context.Unwrap(HttpContext));

            return this.Ok(res);
            //return await EasyWrapper<List<ProductDTO>>.RunAuto<List<ProductDTO>, object>(() =>
            //{ 
                
            //    OperationContext oc = OperationContext.CreateInstanceFromHttp(HttpContext, c =>
            //    {
            //        c.Model = new Portfolio()
            //        {
            //            // Market = (EMarket)Enum.Parse(typeof(EMarket), market)
            //            Market = Enum.Parse<EMarket>(market)
            //        };
            //    });

            //    context.Principal = EasyPrincipal.FromContext(HttpContext);

            //    var res = ((OteloBrandService)this.brandService).GetBookableProductsAsync(context.Unwrap(HttpContext)).GetAwaiter().GetResult();
            //    return res;
            //},
            //context, null);
        }

        [HttpGet]
        //[Route("portfolio")]
        public async Task<IActionResult> Get()
        {
            return await EasyWrapper<BrandDTO>.RunAuto<BrandDTO, object>(() =>
            {
                OperationContext oc = OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                });

                return ((OteloBrandService)this.brandService).GetPortfolioAsync(oc).GetAwaiter().GetResult();
            },
            null, null);
        }

        [HttpGet]
        [Route("mnp-providers")]
        public async Task<IActionResult> MnpProviders()
        {
            return await EasyWrapper<MnpProviderDTO>.RunAuto<MnpProviderDTO, object>(() =>
            {
                OperationContext oc = OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                });

                return ((OteloBrandService)this.brandService).GetMnpProviders(oc).GetAwaiter().GetResult();
            },
            null, null);
        }

        [HttpGet]
        [Route("cache")]
        public async Task<IActionResult> Cache()
        {
            return await EasyWrapper<OteloBrandCacheDTO>.RunAuto<OteloBrandCacheDTO, object>(() =>
            {
                return this.brandCache.Data;
            },
            null, null);
        }

        [HttpGet]
        [Route("promotions")]
        public async Task<IActionResult> GetPromotions(string market, string retailer)
        {
            return await EasyWrapper<PromotionList>.RunAuto<PromotionList, object>(() =>
            {
                return ((OteloBrandService)this.brandService).GetPromotionsAsync(OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                    c.Model = new Portfolio()
                    {
                        Market = (EMarket)Enum.Parse(typeof(EMarket), market)
                    };
                })).GetAwaiter().GetResult();
            },
            null, null);
        }
    }
}
