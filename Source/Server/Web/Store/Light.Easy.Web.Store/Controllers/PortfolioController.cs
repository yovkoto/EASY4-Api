namespace Light.Easy.Web.Store.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Messaging;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Web.Mvc;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;

    public class PortfolioController : EasyBaseController
    {
        private readonly IBus publisher;

        public PortfolioController(IBus publisher)
        {
            this.publisher = publisher;
        }

        [HttpPost]
        public async Task<IActionResult> Index()
        {
            var r = await PortfolioBusReqState.Start(this.publisher, new EasyMicroserviceOperation(this.User));

            return this.Ok(r);
        }

        [HttpGet]
        public async Task RequestPortfolio()
        {
            await this.publisher.Publish<IPortfolioRequest>(new
            {
                OperationId = ContainerContext.Current.Configuration.AppKey
            });
        }
    }
}