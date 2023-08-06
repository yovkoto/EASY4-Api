namespace Light.Easy.Gateway.Api.Controllers.Public
{
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Microsoft.AspNetCore.Mvc;
    using System.Collections.Generic;

    [ApiController]
    [Route("[controller]")]
    public class App : Controller
    {
        [HttpGet("[action]")]
        public IActionResult Start()
        {
            List<EasyContainer> containersConfiguration = ContainerContext.Current.Configuration.Global.Containers;

            return containersConfiguration == null ? this.NotFound("Containers not found in appsettings.json.") : (IActionResult)this.Ok(containersConfiguration);
        }
    }
}
