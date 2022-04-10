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
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;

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
        public async Task<IActionResult> GetBookableProducts(string market)
        {
            //context.Principal = EasyPrincipal.FromContext(HttpContext);

            //var res = await ((OteloBrandService)this.brandService).GetBookableProductsAsync(context.Unwrap(HttpContext));

            //return this.Ok(res);
            return await EasyWrapper<BookableProducts>.RunAutoAsync<BookableProducts, OperationContext>(async () =>
            {

                OperationContext oc = OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                    c.Model = new Portfolio()
                    {
                        // Market = (EMarket)Enum.Parse(typeof(EMarket), market)
                        Market = Enum.Parse<EMarket>(market)
                    };
                });

                var res = await ((OteloBrandService)this.brandService).GetBookableProductsAsync(oc);

                return res;
            }, null);
        }

        [HttpGet]
        [Route("bookable-products-test")]
        public async Task<IActionResult> GetBookableProductsTest(string market)
        {
            return await EasyWrapper<BrandDTO>.RunAutoAsync<BrandDTO, OperationContext>(async () =>
            {

                OperationContext oc = OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                    c.Model = new Portfolio()
                    {
                        Market = EMarket.PUA
                    };
                });

                OperationContext oc1 = OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                    c.Model = new Portfolio()
                    {
                        Market = EMarket.PUC
                    };
                });

                var res = new BookableProducts();
                var resPua = await ((OteloBrandService)this.brandService).GetBookableProductsAsyncTest(oc);
                var resPuc = await ((OteloBrandService)this.brandService).GetBookableProductsAsyncTest(oc1);

                var bookableProds = await ((OteloBrandService)this.brandService).TransferTarriffstoProduct(oc1, new List<BookableProducts> { resPua, resPuc });

                return bookableProds;
            }, null);
        }

        [HttpGet]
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
        [Route("consents")]
        public async Task<IActionResult> GetConsents(string market)
        {
            return await EasyWrapper<ConsentsModel>.RunAuto<ConsentsModel, object>(() =>
            {
                return this.brandCache.Data.Consents;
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
        public async Task<IActionResult> GetPromotions(string market, string retailer, string promocode)
        {
            return await EasyWrapper<PromotionList>.RunAuto<PromotionList, object>(() =>
            {
                return ((OteloBrandService)this.brandService).GetPromotionsAsync(OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                    try
                    {
                        c.Model = new Portfolio()
                        {
                            Market = (EMarket)Enum.Parse(typeof(EMarket), market),
                            PromoCode = String.IsNullOrEmpty(promocode)? null:promocode
                        };
                    }
                    catch (Exception ex) {
                        throw new EasyException(ErrorCodes.Container.Otelo.OteloInvalidMarket, ex);
                    }
                })).GetAwaiter().GetResult();
            },
            null, null);
        }

        [HttpGet]
        [Route("mnp-providers")]
        public async Task<IActionResult> GetMnpProviders()
        {
            return await EasyWrapper<MnpProviderDTO>.RunAuto<MnpProviderDTO, object>(() =>
            {
                return ((OteloBrandService)this.brandService)
                    .GetMnpProvidersAsync(OperationContext.CreateInstanceFromHttp(HttpContext))
                    .GetAwaiter()
                    .GetResult();
            },
            null, null);
        }
    }
}
