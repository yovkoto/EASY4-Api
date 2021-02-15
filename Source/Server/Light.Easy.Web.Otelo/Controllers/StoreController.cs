namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Configuration;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Store.DataAccess.Abstractions;
    using Light.Easy.Store.Web;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    public class PortfolioController : WebStoreController
    {
        IPortfolioService portfolioService;

        public PortfolioController(IPortfolioService portfolioService) {
            this.portfolioService = portfolioService;
        }

        [HttpGet]
        [Route("{action}")]
        public async Task<ActionResult> Portfolio()
        {
            return await EasyWrapper<BrandDTO>.RunAutoAsync<BrandDTO, object>(() =>
            {
                return this.RequestPortfolio();
            },
            null, null);
        }
    }
}