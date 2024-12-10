namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Gateway.Api.Hubs;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    [ApiController]
    [Route("internal/[controller]")]
    [AllowAnonymous]
    public class TmController : EasyBaseController
    {
        private readonly IBrandApiService brandApiService;
        private readonly IConfiguration configuration;
        private readonly IServiceProvider services;

        public TmController(
            IBrandApiService brandApiService,
            IConfiguration configuration,
            IServiceProvider services)
        {
            this.brandApiService = brandApiService;
            this.configuration = configuration;
            this.services = services;
        }
    }
}
