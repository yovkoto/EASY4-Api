namespace Light.Easy.Web.Gateway.Controllers
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [Authorize(Roles = Roles.PortalAdministrator)]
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

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> Read(string id)
        {
            try
            {
                return Ok(await this.cache.GetObjectAsync<object>(id));
            }
            catch
            {
                return Ok(await this.cache.GetObjectAsync<object>(id));
            }
        }

        [HttpDelete("[action]/{id}")]
        public async Task<IActionResult> Remove(string id)
        {
            if (id == "all")
            {
                var all = await this.cache.GetKeys("*");

                foreach (var a in all)
                    await this.cache.RemoveAsync(a);
            }
            // pattern remove
            else if (id.StartsWith("+"))
            {
                var all = await this.cache.GetKeys("*");
                id = id.Substring(1);
                foreach (var a in all)
                    if(a.StartsWith(id))
                        await this.cache.RemoveAsync(a);
            }
            else
                await this.cache.RemoveAsync(id);

            return NoContent();
        }
    }
}
