using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Infrastructure;
using Light.Easy.Store.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Light.Easy.Web.Vf.Controllers
{
    [Route("{controller}")]
    [ApiController]
    public class StoreController : WebStoreController
    {
        [HttpGet]
        [Route("{action}")]
        public async Task<ActionResult> Portfolio() {
            return await EasyWrapper<BrandDTO>.RunAutoAsync<BrandDTO, object>(() =>
            {
                return this.RequestPortfolio();
            }, 
            null, null);
        }
    }
}