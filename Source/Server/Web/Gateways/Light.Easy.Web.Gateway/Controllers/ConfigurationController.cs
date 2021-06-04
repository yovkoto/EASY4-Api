namespace Light.Easy.Web.Gateway.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared.Controllers;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Configuration.EasyConfiguration;

    public class ConfigurationController : ApiController
    {
        private readonly ILogger logger;

        public ConfigurationController(ILogger<ConfigurationController> logger)
        {
            this.logger = logger;
        }

        [HttpGet("[action]/{id}")]
        public async Task<ActionResult<ContainerConfiguration>> Containers(string id)
        {
            this.logger.LogInformation($"get config: {id}");
            return await Task.FromResult(this.Ok(ContainerContext.Current.Configuration.Global));
        }
    }
}
