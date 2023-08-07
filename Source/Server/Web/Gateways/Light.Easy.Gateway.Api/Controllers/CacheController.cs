namespace Light.Easy.Gateway.Api.Controllers
{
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

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> Read(string id)
        {
            return this.Ok(await this.cache.GetObjectAsync<object>(id));
        }

        [HttpDelete("[action]/{id}")]
        public async Task<IActionResult> Remove(string id)
        {
            if (id == "all")
            {
                var all = await this.cache.GetKeys("*");

                foreach (var a in all)
                {
                    await this.cache.RemoveAsync(a);
                }
            }

            // pattern remove
            else if (id.StartsWith("+"))
            {
                var all = await this.cache.GetKeys("*");
                id = id.Substring(1);
                foreach (var a in all)
                {
                    if (a.StartsWith(id))
                    {
                        await this.cache.RemoveAsync(a);
                    }
                }
            }
            else
                await this.cache.RemoveAsync(id);

            return this.NoContent();
        }
    }
}
