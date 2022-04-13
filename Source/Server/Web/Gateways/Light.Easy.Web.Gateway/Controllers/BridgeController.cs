namespace Light.Easy.Web.Gateway.Controllers
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Bridge.Domain.Response;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = Roles.Bridge.SmsSender)]
    public class BridgeController : ControllerBase
    {
        private readonly IBridgeService bridgeService;

        public BridgeController(IBridgeService bridgeService)
        {
            this.bridgeService = bridgeService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Send([FromBody] OperationContextTyped<Bridges> context)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);
            var resp = await this.bridgeService.Send(context.Unwrap());
            return Ok(resp);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Sms(Sms message)
        {
            OperationContextTyped<Bridges> context = new OperationContextTyped<Bridges>()
            {
                Principal = EasyPrincipal.FromContext(HttpContext),
                Model = new Bridges()
                {
                    Messages = new System.Collections.Generic.List<Sms>() { message }
                }
            };

            var resp = await this.bridgeService.Send(context.Unwrap());

            return Ok(resp);
        }
    }
}
