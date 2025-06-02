namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Options;

    [ApiController]
    [Route("api/config")]
    public class ConfigController : ControllerBase
    {
        private readonly ConfigService _config;

        public ConfigController(IOptions<ConfigService> config)
        {
            this._config = config.Value;
        }

        [HttpGet("current")]
        [AllowAnonymous]
        public IActionResult GetConfig()
        {
            var safeConfig = new
            {
                this._config.AppKey,
                this._config.Environment,
                this._config.Global?.Bus?.BrokerType,
                RepositoryType = this._config.Global?.Bus.Repository?.Type,
               // this._config.Global?.Bus.Repository?.Url,
                CacheUrl = this._config.Global?.Cache?.Connection?.Url,
                Containers = new { this._config.Global?.Containers?.Key, this._config.Global?.Containers?.Url },
                //this._config.Global?.Containers?.Key,
                //this._config.Global?.Containers?.Url,

                Elasticsearch = new { this._config.Elasticsearch?.Uri, Username = "****" },
                Logging = new { this._config.Logging?.Enrich }
            };

            return this.Ok(safeConfig);
        }
    }

}
