namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;

    [ApiController]
    [Route("{controller}")]
    public class PortfolioController : WebStoreController
    {
        IBrandContainerService brandService;

        public PortfolioController(IBrandContainerService brandService)
        {
            this.brandService = brandService;
        }

        [HttpGet]
        [Route("bookable-products")]
        public async Task<ActionResult> GetBookableProducts(string market)
        {
            return await EasyWrapper<BookableProducts>.RunAutoAsync<BookableProducts, object>(() =>
            {
                OperationContext oc = OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                    c.model = new Portfolio()
                    {
                        market = (EMarket)Enum.Parse(typeof(EMarket), market)
                    };
                });

                return ((OteloBrandService)this.brandService).GetBookableProductsAsync(oc).Result;
            },
            null, null);
        }

        [HttpGet]
        [Route("portfolio")]
        public async Task<ActionResult> GetPortfolio(string market)
        {
            return await EasyWrapper<BrandDTO>.RunAutoAsync<BrandDTO, object>(() =>
            {
                OperationContext oc = OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                });

                return ((OteloBrandService)this.brandService).GetPortfolioAsync(oc).Result;
            },
            null, null);
        }

        [HttpGet]
        [Route("promotions")]
        public async Task<ActionResult> GetPromotions(string market, string retailer)
        {
            return await EasyWrapper<PromotionList>.RunAutoAsync<PromotionList, object>(() =>
            {
                return ((OteloBrandService)this.brandService).GetPromotionsAsync(OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                    c.model = new Portfolio()
                    {
                        market = (EMarket)Enum.Parse(typeof(EMarket), market)
                    };
                })).Result;
            },
            null, null);
        }

        //[HttpGet]
        //[Route("{action}")]
        //public async Task<ActionResult> Portfolio()
        //{
        //    return await EasyWrapper<BrandDTO>.RunAutoAsync<BrandDTO, object>(() =>
        //    {
        //        return this.RequestPortfolio();
        //    },
        //    null, null);
        //}
    }
}
