namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Gateway.Api.Hubs;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;
    using Newtonsoft.Json;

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
        public async Task Login(OperationContextTyped<LoginData> context)
        {
            // context.Principal = EasyPrincipal.FromContext(this.HttpContext);
            await this.bus.Publish(context);
        }
    }
}
