namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class ConsentsController : EasyBaseController
    {
        IBrandContainerService brandService;

        public ConsentsController(IBrandContainerService brandService)
        {
            this.brandService = brandService;
        }

        [HttpGet]
        [Route("consents")]
        public async Task<IActionResult> GetConsents(string market)
        {
            return await EasyWrapper<ConsentsModel>.RunAuto<ConsentsModel, object>(() =>
            {
                return ((OteloBrandService)this.brandService).GetConsents(OperationContext.CreateInstanceFromHttp(HttpContext));
            },
            null, null);
        }
    }
}
