namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Gateway.Api.Hubs;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;

    [ApiController]
    [Route("[controller]")]
    public class PortalController : Controller
    {
        private readonly IHubContext<PortalHub> _portalHub;
        private readonly IBus _bus;

        public PortalController(IHubContext<PortalHub> portalHub, IBus bus)
        {
            _portalHub = portalHub;
            _bus = bus;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginData loginData)
        {
            //test purposes don't use LoginData
            loginData.ReactionStack.Push(new Reaction() { Type = "Bus", Target = "Gateway" });

            await _bus.Publish(loginData, x =>
            {
                x.Headers.Set(Constants.Security.Token, EasyPrincipal.GetToken(EasyPrincipal.ForDemo()));
            });

            string message = "User " + loginData.Username + " logged in successfully.";
            await _portalHub.Clients.User(loginData.ConnectionId).SendAsync("ReceiveCustomerLoginInformation", message);

            return Ok("hello");
        }
    }
}
