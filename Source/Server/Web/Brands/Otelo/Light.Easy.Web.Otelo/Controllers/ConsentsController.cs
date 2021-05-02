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

    /*
     * 2021-05-02 sm subject for removal
     * GetConsents moved to BrandCache
     * Patch is a part from customer
     */

    //[ApiController]
    //[Route("[controller]")]
    //public class ConsentsController : EasyBaseController
    //{
    //    IBrandContainerService brandService;
    //    BusinessLogic.Abstractions.ICustomerService customerService;

    //    public ConsentsController(IBrandContainerService brandService, BusinessLogic.Abstractions.ICustomerService customerService)
    //    {
    //        this.brandService = brandService;
    //        this.customerService = customerService;
    //    }

    //    [HttpGet]
    //    [Route("consents")]
    //    public async Task<IActionResult> GetConsents(string market)
    //    {
    //        return await EasyWrapper<ConsentsModel>.RunAuto<ConsentsModel, object>(() =>
    //        {
    //            return ((OteloBrandService)this.brandService).GetConsents(OperationContext.CreateInstanceFromHttp(HttpContext));
    //        },
    //        null, null);
    //    }

    //    // TODO: REVIVE IT!!!!
    //    [HttpPatch]
    //    [Route(nameof(PatchConsents))]
    //    public async Task<IActionResult> PatchConsents(OperationContextTyped<CustomerConsents> context)
    //    {
    //        context.Principal = EasyPrincipal.FromContext(HttpContext);
    //        var t = await this.customerService.UpdateConsents(context.Unwrap());

    //        return this.Ok(t);
    //    }
    //}
}
