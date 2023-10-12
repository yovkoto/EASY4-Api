namespace Light.Easy.Gateway.Api.Controllers
{
    using Easy.Domain.Common.Extensions;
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
            if (this.Request.Headers.TryGetValue("ConnectionId", out var ConnectionId))
            {
                context.Unwrap();
                CustomerDTO customer = context.Model as CustomerDTO;
                customer.ConnectionId = ConnectionId;

                string authorizationHeader = this.Request.Headers[HeaderNames.Authorization];
                string accessToken = null;

                if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer "))
                {
                    accessToken = authorizationHeader.Substring("Bearer ".Length).Trim();
                }

                context.Headers["token"] = accessToken;
                await this.bus.Publish(context);
            }
        }
    }
}
