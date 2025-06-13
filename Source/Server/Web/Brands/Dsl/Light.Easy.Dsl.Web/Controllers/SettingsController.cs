namespace Light.Easy.Dsl.Web.Controllers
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
        public IActionResult GetAllSettings()
        {
            var result = new AppSettingsDTO();
            //{
            //    Easy = this._config.GetSection("Easy").Exists()
            //        ? this._config.GetSection("Easy").Get<EasySettings>()
            //        : null,
            //    Serilog = this._config.GetSection("Serilog").Exists()
            //        ? this._config.GetSection("Serilog").Get<SerilogSettings>()
            //        : null,
            //    Swagger = this._config.GetSection("Swagger").Exists()
            //        ? this._config.GetSection("Swagger").Get<SwaggerSettings>()
            //        : null
            //};

            this._config.GetSection("Swagger").Bind(result.Swagger = new SwaggerSettings());
            this._config.GetSection("Serilog").Bind(result.Serilog = new SerilogSettings());
            this._config.GetSection("Easy").Bind(result.Easy = new EasySettings());

            return this.Ok(result);
        }
    }
}
