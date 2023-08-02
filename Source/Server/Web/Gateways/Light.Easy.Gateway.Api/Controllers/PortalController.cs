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
        private readonly IHubContext<PortalHub> portalHub;
        private readonly IBus bus;

        public PortalController(IHubContext<PortalHub> portalHub, IBus bus)
        {
            this.portalHub = portalHub;
            this.bus = bus;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginData loginData)
        {
            loginData.ReactionStack.Push(new Reaction() { Type = "Bus", Target = "Gateway" });

            await this.bus.Publish(loginData, x =>
            {
                x.Headers.Set(Constants.Security.Token, EasyPrincipal.GetToken(EasyPrincipal.ForDemo()));
            });

            string message = "User " + loginData.Username + " logged in successfully.";
            await this.portalHub.Clients.User(loginData.ConnectionId).SendAsync("ReceiveCustomerLoginInformation", message);

            return Ok("hello");
        }
    }
}
