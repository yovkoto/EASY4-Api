namespace Light.Easy.Web.Gateway.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Controllers;
    using Microsoft.AspNetCore.Mvc;
    using static Light.Easy.Domain.Shared.Configuration.EasyConfiguration;

    [Route("{controller}")]
    [ApiController]
    public class ConfigurationController : ApiController
    {
        [HttpGet]
        [Route("{action}/{id}")]
        public async Task<ActionResult<ContainerConfiguration>> Containers(string id)
        {
            Console.WriteLine($"get config: {id}");
            return this.Ok(ContainerContext.Current.Configuration.Global);
        }
    }
}
