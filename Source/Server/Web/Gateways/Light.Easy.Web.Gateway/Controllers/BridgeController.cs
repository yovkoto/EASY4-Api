namespace Light.Easy.Web.Gateway.Controllers
{
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Domain.Security;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Linq;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = "SmsSenderPolicy")]
    public class BridgeController : ControllerBase
    {
        private readonly IBridgeService bridgeService;

        public BridgeController(IBridgeService bridgeService)
        {
            this.bridgeService = bridgeService;
        }

        [HttpPost("[action]")]
        public IActionResult Send([FromBody] OperationContextTyped<Bridges> context)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);
            var resp = this.bridgeService.Send(context.Unwrap());
            if (resp.Count() == 1)
            {
                if (resp.First().Error)
                {
                    return StatusCode(resp.First().Status, resp.First());
                }
            }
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
                    Messages = new System.Collections.Generic.List<object>() { message }
                }
            };

            var resp = this.bridgeService.Send(context);

            if (resp.Count() == 1)
            {
                if (resp.First().Error)
                {
                    return StatusCode(resp.First().Status, resp.First());
                }
            }
            return Ok(resp);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Email(Email message)
        {
            OperationContextTyped<Bridges> context = new OperationContextTyped<Bridges>()
            {
                Principal = EasyPrincipal.FromContext(HttpContext),
                Model = new Bridges()
                {
                    Messages = new System.Collections.Generic.List<object>() { message }
                }
            };

            var resp = this.bridgeService.Send(context);

            if (resp.Count() == 1)
            {
                if (resp.First().Error)
                {
                    return StatusCode(resp.First().Status, resp.First());
                }
            }

            return Ok(resp);
        }


        [HttpPost("[action]")]
        [ApiExplorerSettings(IgnoreApi = true)] // hide the action - not visible for multiple parallel smes
        public async Task<IActionResult> SendAsyncParallel([FromBody] OperationContextTyped<Bridges> context)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);
            var resp = await this.bridgeService.SendAsyncParallel(context.Unwrap());
            return Ok(resp);
        }
    }
}
