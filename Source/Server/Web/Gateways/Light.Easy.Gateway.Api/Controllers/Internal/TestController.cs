namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Gateway.Api.Hubs;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using System.Threading.Tasks;

    [ApiController]
    [Route("internal/[controller]")]
    [AllowAnonymous]
    public class TestController : EasyBaseController
    {
        private readonly IBrandApiService brandApiService;
        private readonly IConfiguration configuration;
        private readonly IServiceProvider services;

        public TestController(
            IBrandApiService brandApiService,
            IConfiguration configuration,
            IServiceProvider services)
        {
            this.brandApiService = brandApiService;
            this.configuration = configuration;
            this.services = services;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Hub(ReactionHub model)
        {
            using (var scope = this.services.CreateScope())
            {
                var hh = scope.ServiceProvider.GetServices<Hub>();

                foreach (var h in hh)
                {
                    if (h is PortalHub)
                        await ((PortalHub)h).SendMessageToSpecificUser(model.Username, model.WindowId, "{\"ok\": true}", "sendAvailabilityResponse");
                }
            }

            return null;
        }
    }

    public class ReactionHub
    {
        public string WindowId { get; set; }

        public string Username { get; set; }

    }
}
