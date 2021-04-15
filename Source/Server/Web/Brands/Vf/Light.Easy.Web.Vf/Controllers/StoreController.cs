namespace Light.Easy.Web.Vf.Controllers
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Store.Web;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    public class StoreController : WebStoreController
    {
        [HttpGet]
        [Route("{action}")]
        public async Task<IActionResult> Portfolio()
        {
            return await EasyWrapper<BrandDTO>.RunAuto<BrandDTO, object>(() =>
            {
                return this.RequestPortfolio();
            },
            null, null);
        }
    }
}