namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Net.Http.Headers;

    [ApiController]
    [Route("[controller]")]
    public class PortalController : Controller
    {
        private readonly IBus bus;
        private readonly ILogger<PortalController> logger;

        public PortalController(IBus bus, ILogger<PortalController> logger)
        {
            this.bus = bus;
            this.logger = logger;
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

        [HttpPost("[action]")]
        public async Task Initiate(OperationContextTyped<OrderInitiateDTO> context)
        {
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
}
