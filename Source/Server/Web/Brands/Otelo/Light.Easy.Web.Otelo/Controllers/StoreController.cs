namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Store.DataAccess.Abstractions;
    using Light.Easy.Store.Web;

    public class PortfolioController : WebStoreController
    {
        IBrandService brandService;

        public PortfolioController(IBrandService brandService) {
            this.brandService = brandService;
        }

        //[HttpGet]
        //[Route("{action}")]
        //public async Task<ActionResult> Portfolio()
        //{
        //    return await EasyWrapper<BrandDTO>.RunAutoAsync<BrandDTO, object>(() =>
        //    {
        //        return this.RequestPortfolio();
        //    },
        //    null, null);
        //}
    }
}
