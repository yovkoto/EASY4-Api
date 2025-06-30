namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using System;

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
