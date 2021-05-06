namespace Light.Easy.Web.Gateway.Controllers
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;


    [Route("[controller]")]
    // [Authorize(Roles = Roles.PortalAdministrator)]
    public class CacheController : EasyBaseController
    {
        private readonly ICache cache;

        public CacheController(ICache cache)
        {
            this.cache = cache;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await this.cache.GetKeys("*"));
        }

        [HttpDelete]
        [Route("[action]/{id}")]
        public async Task<IActionResult> Remove(string id)
        {
            await this.cache.RemoveAsync(id);

            return NoContent();
        }
    }
}
