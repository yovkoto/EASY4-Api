namespace Light.Easy.Web.Otelo.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using BusinessLogic;
    using Domain.Model;
    using Domain.Model.Consent;
    using Domain.Model.Customer;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

    [Authorize(Policy = Policies.Authenticated)]
    public class PortfolioController : EasyBaseController
    {
        private readonly IBrandContainerService brandService;
        private readonly ILogger<CustomerController> logger;
        private readonly BrandCache brandCache;

        public PortfolioController(
            IBrandContainerService brandService,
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
            return await EasyWrapper<BookableProducts>.RunAutoAsync<BookableProducts, OperationContext>(
                () =>
            {
                return Task.FromResult(Enum.Parse<EMarket>(market) == EMarket.PUC ? brandCache.Data.TarifsPUC : brandCache.Data.TarifsPUA);
            }, null);
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return await EasyWrapper<BrandDTO>.RunAuto<BrandDTO, object>(
                () =>
            {
                OperationContext oc = OperationContext.CreateInstanceFromHttp(HttpContext, c => { });

                return ((OteloBrandService)brandService).GetPortfolioAsync(oc).GetAwaiter().GetResult();
            },
                null, null);
        }

        [HttpGet]
        [Route("consents")]
        public async Task<IActionResult> GetConsents(string market)
        {
            return await EasyWrapper<ConsentsModel>.RunAuto<ConsentsModel, object>(
                () =>
            {
                return brandCache.Data.Consents;
            },
                null, null);
        }

        [HttpGet]
        [Route("cache")]
        public async Task<IActionResult> Cache()
        {
            return await EasyWrapper<OteloBrandCacheDTO>.RunAuto<OteloBrandCacheDTO, object>(
                () =>
            {
                return brandCache.Data;
            },
                null, null);
        }

        [HttpGet]
        [Route("promotions")]
        public async Task<IActionResult> GetPromotions(string market, string retailer, string promocode)
        {
            return await EasyWrapper<List>.RunAuto<List, object>(
                () =>
            {
                return ((OteloBrandService)brandService).GetPromotionsAsync(OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                    try
                    {
                        c.Model = new Portfolio()
                        {
                            Market = (EMarket)Enum.Parse(typeof(EMarket), market),
                            PromoCode = string.IsNullOrEmpty(promocode) ? null : promocode
                        };
                    }
                    catch (Exception ex)
                    {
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
            return await EasyWrapper<MnpProviderDTO>.RunAuto<MnpProviderDTO, object>(
                () =>
            {
                return brandCache.Data.MnpProviders;
            },
                null, null);
        }
    }
}
