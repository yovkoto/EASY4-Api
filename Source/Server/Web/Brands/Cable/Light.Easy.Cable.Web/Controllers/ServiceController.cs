namespace Light.Easy.Cable.Web.Controllers
{
    using Light.Easy.Cable.BusinessLogic;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Domain.Shared.Utils;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class ServiceController : ControllerBase
    {
        private readonly CableCache brandCache;

        public ServiceController(CableCache brandCache)
        {
            this.brandCache = brandCache;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetPortfolio()
        {
            return await EasyWrapper<ApiPortfolio>.RunAuto<ApiPortfolio, object>(
                () =>
            {
                return this.brandCache.Data.ApiPortfolio;
            },
                null, null);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Cache()
        {
            return await EasyWrapper<CableBrandCacheDTO>.RunAuto<CableBrandCacheDTO, object>(
                () =>
            {
                return this.brandCache.Data;
            },
                null, null);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetMnp()
        {
            return await EasyWrapper<ApiMnpC>.RunAuto<ApiMnpC, object>(
                () =>
            {
                return this.brandCache.Data.MnpProviders;
            },
                null, null);
        }
    }
}
