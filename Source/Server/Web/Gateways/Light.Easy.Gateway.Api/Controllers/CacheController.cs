namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
#if DEBUG
    [Light.Easy.Domain.Web.Attributes.AuthorizeRoles(Roles.PortalAdministrator, Roles.E3User)]
#else
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = Roles.PortalAdministrator)]
#endif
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
            return this.Ok(await this.cache.GetKeys("*"));
        }

        [HttpGet("{pattern}")]
        public async Task<IActionResult> GetPattern(string pattern)
        {
            return this.Ok(await this.cache.GetKeys(pattern));
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> Read(string id)
        {
            return this.Ok(await this.cache.GetObjectAsync<object>(id));
        }

        [HttpDelete("[action]/{id}")]
        public async Task<IActionResult> Remove(string id)
        {
            if (id.IndexOf("*") >= 0)
            {
                var all = await this.cache.GetKeys(id);

                foreach (var a in all)
                {
                    await this.cache.RemoveAsync(a);
                }
            }
            else
            {
                await this.cache.RemoveAsync(id);
            }

            return this.NoContent();
        }

        [HttpDelete("[action]")]
        public async Task<IActionResult> RemoveBatch([FromBody] List<string> cacheKeys)
        {
            return this.Ok(await this.cache.RemoveBatch(cacheKeyPatterns));
        }
    }
}
