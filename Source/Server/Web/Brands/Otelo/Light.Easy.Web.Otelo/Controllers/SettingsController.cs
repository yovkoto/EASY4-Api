namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Domain.Shared.GlobalConfigSettings;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;

    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        private readonly IConfiguration _config;

        public SettingsController(IConfiguration config)
        {
            this._config = config;
        }

        [HttpGet("all")]
        [AllowAnonymous]
        public IActionResult GetConfig()
        {
            var appSettings = new AppSettingsDTO();

            this._config.GetSection("StaticOteloGlobal").Bind(appSettings.StaticOteloGlobal = new StaticOteloGlobalSettings());
            this._config.GetSection("Swagger").Bind(appSettings.Swagger = new SwaggerSettings());
            this._config.GetSection("Serilog").Bind(appSettings.Serilog = new SerilogSettings());
            this._config.GetSection("Easy").Bind(appSettings.Easy = new EasySettings());

            return this.Ok(appSettings);
        }
    }
}
