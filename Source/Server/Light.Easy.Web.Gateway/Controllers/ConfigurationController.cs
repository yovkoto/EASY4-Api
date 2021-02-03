using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Light.Easy.Domain.Shared.Configuration;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Controllers;
using Light.Easy.Domain.Web.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Light.Easy.Web.Gateway.Controllers
{
    [Route("{controller}")]
    [ApiController]
    public class ConfigurationController : ApiController
    {
        [HttpGet]
        [Route("{action}")]
        public async Task<ActionResult<IEnumerable<EasyContainer>>> Containers()
        {
            return this.Ok(ContainerContext.Current.Configuration.Containers);
        }
    }
}