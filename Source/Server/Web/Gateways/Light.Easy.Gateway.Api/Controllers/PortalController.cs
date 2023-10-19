namespace Light.Easy.Gateway.Api.Controllers
{
    using Easy.Domain.Common.Extensions;
    using Easy.Domain.Shared.Models;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Primitives;
    using Microsoft.Net.Http.Headers;
    using Light.Easy.Domain.Common.Context;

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
            //CustomerLogin
            if (this.Request.Headers.TryGetValue("ConnectionId", out var connectionId))
            {
                context.Unwrap();
                CustomerDTO customer = context.Model as CustomerDTO;
                customer.ConnectionId = connectionId;

                string authorizationHeader = this.Request.Headers[HeaderNames.Authorization];
                string accessToken = null;

                if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer "))
                {
                    accessToken = authorizationHeader["Bearer ".Length..].Trim();
                }

                context.Headers["token"] = accessToken;
                await this.bus.Publish(context);
            }
        }

        [HttpPost("initiate")]
        public async Task Initiate(OperationContextTyped<CustomerDTO> context)
        {
        }
    }
}
