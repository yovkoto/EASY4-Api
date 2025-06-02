namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Web.Otelo.BusinessLogic.ConfigSettings;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;

    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public SettingsController(IConfiguration configuration)
        {
            this._configuration = configuration;
        }

        [HttpGet("all")]
        [AllowAnonymous]
        public IActionResult GetConfig()
        {
            var appSettings = new OteloSettingsDTO();

            this._configuration.GetSection("StaticOteloGlobal").Bind(appSettings.StaticOteloGlobal = new StaticOteloGlobalSettings());
            this._configuration.GetSection("Swagger").Bind(appSettings.Swagger = new SwaggerSettings());
            this._configuration.GetSection("Serilog").Bind(appSettings.Serilog = new SerilogSettings());
            this._configuration.GetSection("Easy").Bind(appSettings.Easy = new EasySettings());

            return this.Ok(appSettings);
        }
    }
}
