namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Gateway.Domain.Response;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json.Linq;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Roles;
    using Microsoft.AspNetCore.SignalR;
    using Light.Easy.Gateway.Api.Hubs;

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
                    if(h is PortalHub)
                        await ((PortalHub) h).SendMessageToSpecificUser(model.Username, model.WindowId, "{\"ok\": true}" , "sendAvailabilityResponse");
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
