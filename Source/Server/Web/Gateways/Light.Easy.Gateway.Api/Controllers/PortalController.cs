namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Net.Http.Headers;

    [ApiController]
    [Route("[controller]")]
    public class PortalController : Controller
    {
        private readonly IBus bus;

        public PortalController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpPost("login")]
        public async Task Login(OperationContextTyped<CustomerDTO> context)
        {
            if (Request.Headers.TryGetValue("ConnectionId", out var ConnectionId))
            {
                //var accessToken = Request.Headers[HeaderNames.Authorization];

                //https://github.com/JamesNK/Newtonsoft.Json/issues/1713
                EasyPrincipal principal = EasyPrincipal.FromContext(this.HttpContext);
                PrincipalDTO serializedPrincipal = new PrincipalDTO
                {
                    Firstname = principal.Firstname,
                    RetailerName = principal.RetailerName,
                    Surname = principal.Surname,
                    UnitySalesId = principal.UnitySalesId,
                    VoId = principal.VoId,
                    Username = principal.Username,
                    VPKN = principal.VPKN,
                    IsDealer = principal.IsDealer,
                    IdentityName = principal.Identity.Name
                };
                context.PrincipalDTO = serializedPrincipal;
                context.Unwrap();
                CustomerDTO customer = context.Model as CustomerDTO;
                customer.ConnectionId = ConnectionId;
                await this.bus.Publish(context);
            }
        }
    }
}
