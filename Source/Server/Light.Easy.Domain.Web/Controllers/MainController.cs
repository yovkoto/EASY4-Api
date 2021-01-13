using Light.Easy.Domain.Shared.Context;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Domain.Web.Controllers
{
    [Route("{controller}")]
    public class MainController : ApiController
    {
        [HttpGet]
        [Route("{action}")]
        public async Task<ActionResult<ContainerContext>> Context()
        {
            return this.Ok(ContainerContext.Current);
        }
    }
}
