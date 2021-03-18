namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;

    [ApiController]
    [Route("{controller}")]
    public class ConsentsController : WebStoreController
    {
        IBrandContainerService brandService;

        public ConsentsController(IBrandContainerService brandService)
        {
            this.brandService = brandService;
        }

        [HttpGet]
        [Route("consents")]
        public async Task<ActionResult> GetConsents(string market)
        {
            return await EasyWrapper<Consents>.RunAutoAsync<Consents, object>(() =>
            {
                return ((OteloBrandService)this.brandService).GetConsents(OperationContext.CreateInstanceFromHttp(HttpContext));
            },
            null, null);
        }
    }
}
