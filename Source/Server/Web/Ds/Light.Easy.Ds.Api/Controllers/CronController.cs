namespace Light.Easy.Ds.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Authorize(Policy = Policies.AlowedClientApps)]
    public class CronController : Controller
    {
        private readonly ISignerService signerService;

        public CronController(ISignerService signerService)
        {
            this.signerService = signerService;
        }

        [HttpPut]
        [Route("~/orders/cancel/latest")]
        public async Task<IActionResult> CancelOrDelIdentLatest() =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContext>(
                async () =>
                {
                    await this.signerService.CancelOrDeleteIdentLatest();

                    return BaseWrapperResponse.Ok(new { });
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);
    }
}
