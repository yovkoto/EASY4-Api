namespace Light.Easy.Epos.Web.Controllers
{
    using Light.Easy.Domain.Shared.GlobalConfigSettings;
    using Light.Easy.Domain.Shared.GlobalConfigSettings.EposConfigSettings;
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
        public IActionResult GetAllSettings()
        {
            var result = new AppSettingsDTO();

            this._config.GetSection("Swagger").Bind(result.Swagger = new SwaggerSettings());
            this._config.GetSection("Serilog").Bind(result.Serilog = new SerilogSettings());
            this._config.GetSection("Easy").Bind(result.Easy = new EasySettings());
            this._config.GetSection("EposSettings").Bind(result.EposSettings = new EposSettings());

            return this.Ok(result);
        }
    }
}
