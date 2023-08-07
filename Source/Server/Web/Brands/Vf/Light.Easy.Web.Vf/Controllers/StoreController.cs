namespace Light.Easy.Web.Vf.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Store.Web;
    using Microsoft.AspNetCore.Mvc;

    public class StoreController : WebStoreController
    {
        [HttpGet("[action]")]
        public async Task<IActionResult> Portfolio()
        {
            return await EasyWrapper<BrandDTO>.RunAuto<BrandDTO, object>(
                () =>
            {
                return this.RequestPortfolio();
            },
                null, null);
        }
    }
}