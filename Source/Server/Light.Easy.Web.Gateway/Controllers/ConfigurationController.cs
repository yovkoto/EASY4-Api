using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Controllers;
using Microsoft.AspNetCore.Mvc;
using static Light.Easy.Domain.Shared.Configuration.EasyConfiguration;

namespace Light.Easy.Web.Gateway.Controllers
{
    [Route("{controller}")]
    [ApiController]
    public class ConfigurationController : ApiController
    {
        [HttpGet]
        [Route("{action}")]
        public async Task<ActionResult<GlobalContainerConfiguration>> Containers()
        {
            return this.Ok(ContainerContext.Current.Configuration.Global);
        }
    }
}