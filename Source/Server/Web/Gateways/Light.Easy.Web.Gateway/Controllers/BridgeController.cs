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
    //[Authorize(Roles = Roles.PortalAdministrator)]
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
            var resp = string.Empty;
            context.Principal = EasyPrincipal.FromContext(HttpContext);
            var bag = await this.bridgeService.Send(context.Unwrap());
            IApiResponse<BridgeResponseModel> response;
            while (!bag.IsEmpty)
            {
                if (bag.TryTake(out response))
                {
                    if (!response.Ok)
                    {
                        resp += $"Smes:{(response.Error.Inner as Smes)?.Mobile} " +
                           $"Email:{(response.Error.Inner as Mail)?.Email} " +
                           $"State:";
                        resp += $"Error:{response.Error.Status}/{response.Error.Detail.Text} - ";
                    }
                    else
                    {
                        resp += $"Smes:{(response.Result.Request.Data as Smes)?.Mobile} " +
                           $"Email:{(response.Result.Request.Data as Mail)?.Email} " +
                           $"State:";
                        resp += $"{response.Result.Raw} - ";
                    }
                }
            }

            return Ok(resp);
        }
    }
}
