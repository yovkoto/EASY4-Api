namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Net.Http.Headers;
    using System.Threading.Tasks;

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
        public async Task Login(OperationContextTyped<CustomerLogin> context)
        {
            // CustomerLogin
            string authorizationHeader = this.Request.Headers[HeaderNames.Authorization];
            string accessToken = null;

            if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer "))
            {
                accessToken = authorizationHeader["Bearer ".Length..].Trim();
            }

            context.Token = accessToken;
            await this.bus.Publish(context);
        }

        /*        [HttpPost("[action]")]
                public async Task Initiate([FromBody] OperationContextTyped<OrderInitiateDTO> context)
                {
                    string authorizationHeader = this.Request.Headers[HeaderNames.Authorization];
                    string accessToken = null;

                    if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer "))
                    {
                        accessToken = authorizationHeader["Bearer ".Length..].Trim();
                    }

                    context.Token = accessToken;
                    await this.bus.Publish(context);
                }*/
    }
}
