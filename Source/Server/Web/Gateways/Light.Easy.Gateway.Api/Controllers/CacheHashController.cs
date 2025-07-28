namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [Authorize(Roles = Roles.PortalAdministrator)]
    public class CacheHashController : EasyBaseController
    {
        private readonly ICache cache;

        public CacheHashController(ICache cache)
        {
            this.cache = cache;
        }

        [HttpGet("{hash}")]
        public async Task<IActionResult> Get(string hash)
        {
            return this.Ok(await this.cache.HashKeysAsync(hash));
        }

        [HttpGet("[action]/{hash}/{id}")]
        public async Task<IActionResult> Read(string hash, string id)
        {
            return this.Ok(await this.cache.HashGetAsync<object>(hash, id));
        }

        [HttpDelete("[action]/{hash}/{id}")]
        public async Task<IActionResult> Remove(string hash, string id)
        {
            if (id == "all")
            {
                await this.cache.HashDeleteAsync(hash, await this.cache.HashKeysAsync(hash));
            }
            else if (id.StartsWith("+")) // pattern remove
            {
                var allKeys = await this.cache.HashKeysAsync(hash);
                id = id.Substring(1);
                foreach (var a in allKeys)
                {
                    if (a.StartsWith(id))
                    {
                        await this.cache.HashDeleteAsync(hash, a);
                    }
                }
            }
            else
            {
                await this.cache.HashDeleteAsync(hash, id);
            }

            return this.NoContent();
        }
    }
}
