namespace Light.Easy.Web.Vf.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Vf.BusinessLogic;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;

    public class PortfolioController : EasyBaseController
    {
        private readonly IPortfolioService portfolioService;
        private readonly IBus bus;
        private readonly IBrandContainerService brandService;

        public PortfolioController(IPortfolioService portfolioService, IBus bus, IBrandContainerService brandService)
        {
            this.portfolioService = portfolioService;
            this.bus = bus;
            this.brandService = brandService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPortfolio()
        {
            return await EasyWrapper<BrandDTO>.RunAuto<BrandDTO, object>(
                () =>
                {
                    OperationContext operationContext = OperationContext.CreateInstanceFromHttp(this.HttpContext, c => { });
                    return ((VfBrandService)this.brandService).GetPortfolioAsync(operationContext).GetAwaiter().GetResult();
                },
                null, null);
        }
    }
}
