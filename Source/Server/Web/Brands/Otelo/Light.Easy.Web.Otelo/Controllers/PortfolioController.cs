namespace Light.Easy.Web.Otelo.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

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
                return Task.FromResult(Enum.Parse<EMarket>(market) == EMarket.PUC ? this.brandCache.Data.TarifsPUC : this.brandCache.Data.TarifsPUA);
            }, null);
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return await EasyWrapper<BrandDTO>.RunAuto<BrandDTO, object>(
                () =>
            {
                OperationContext oc = OperationContext.CreateInstanceFromHttp(this.HttpContext, c => { });

                return ((OteloBrandService)this.brandService).GetPortfolioAsync(oc).GetAwaiter().GetResult();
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
                return this.brandCache.Data.Consents;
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
                return this.brandCache.Data;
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
                return this.brandCache.Data.Promotions;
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
                return this.brandCache.Data.MnpProviders;
            },
                null, null);
        }
    }
}
