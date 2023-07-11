namespace Light.Easy.Gateway.Api.Controllers.Public
{
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;

    [ApiController]
    [Route("[controller]")]
    public class App : Controller
    {
        private readonly IConfiguration _configuration;

        public App(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("[action]")]
        public IActionResult Start()
        {
            var containersConfiguration = ContainerContext.Current.Configuration.Global.Containers;

            if (containersConfiguration == null)
                return NotFound("Containers not found in appsettings.json.");

            return Ok(containersConfiguration);
        }
    }
}
