namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Threading.Tasks;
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
        public async Task Login(OperationContextTyped<LoginData> context)
        {
            EasyPrincipal principal = EasyPrincipal.FromContext(this.HttpContext);
            PrincipalDTO serializedPrincipal = new PrincipalDTO
            {
                //Claims = principal.Claims,
                Firstname = principal.Firstname,
                RetailerName = principal.RetailerName,
                Surname = principal.Surname,
                UnitySalesId = principal.UnitySalesId,
                VoId = principal.VoId,
                Username = principal.Username,
                VPKN = principal.VPKN,
                IsDealer = principal.IsDealer,
            };
            context.PrincipalDTO = serializedPrincipal;
            await this.bus.Publish(context);
        }
    }
}
