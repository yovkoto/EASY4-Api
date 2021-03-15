namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;

    [ApiController]
    [Route("{controller}")]
    public class CustomerController : WebStoreController
    {
        IBrandContainerService brandService;
        ICustomerService customerService;

        public CustomerController(IBrandContainerService brandService,
            ICustomerService customerService)
        {
            this.brandService = brandService;
            this.customerService = customerService;
        }

        [HttpPost]
        [Route("{action}")]
        public async Task<ActionResult> Login(CustomerLogin login)
        {
            return await EasyWrapper<ProcessDTO>.RunAutoAsync<ProcessDTO, object>(() =>
            {
                return ((OteloBrandService)this.brandService).Login(OperationContext.CreateInstanceFromHttp(HttpContext, c =>
                {
                    c.model = login;
                })).Result;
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
