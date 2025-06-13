namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Shared.GlobalConfigSettings;
    using Light.Easy.Domain.Shared.GlobalConfigSettings.OsfConfigSettings;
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
            this._config.GetSection("ConnectionStrings").Bind(result.ConnectionStrings = new ConnectionStrings());
            this._config.GetSection("OsfSettings").Bind(result.OsfSettings = new OsfSettings());
            this._config.GetSection("Easy").Bind(result.Easy = new EasySettings());

            return this.Ok(result);
        }
    }
}
