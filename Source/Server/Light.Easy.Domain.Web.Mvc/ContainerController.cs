namespace Light.Easy.Domain.Web.Mvc.Controllers
{
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Models.Info;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class ContainerController : EasyBaseController
    {
        [HttpGet]
        [Route("[action]")]
        [AllowAnonymous]
        public IActionResult Version()
        {
            return Ok(ContainerInfo.Get());
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult Context()
        {
            return Ok(ContainerContext.Current);
        }
    }
}
