namespace Light.Easy.Fibre.Web.Controllers
{
    using Light.Easy.Domain.Shared.GlobalConfigSettings;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;

    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        private readonly IConfiguration _config;

        public SettingsController(IConfiguration config)
        {
            _config = config;
        }

        [HttpGet("all")]
        public IActionResult GetAllSettings()
        {
            var result = new AppSettingsDTO();

            _config.GetSection("Swagger").Bind(result.Swagger = new SwaggerSettings());
            _config.GetSection("Serilog").Bind(result.Serilog = new SerilogSettings());
            _config.GetSection("ConnectionStrings").Bind(result.ConnectionStrings = new ConnectionStrings());
            _config.GetSection("Easy").Bind(result.Easy = new EasySettings());

            return Ok(result);
        }
    }
}
