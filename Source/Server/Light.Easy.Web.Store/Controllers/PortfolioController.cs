namespace Light.Easy.Web.Store.Controllers
{
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Controllers;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    public class PortfolioController : ApiController
    {
        private readonly IBus publisher;

        public PortfolioController(IBus publisher)
        {
            this.publisher = publisher;
        }

        public async Task<IActionResult> Index()
        {
            await this.RequestPortfolio();

            return Ok();
        }

        async Task RequestPortfolio()
        {
            await this.publisher.Publish<PortfolioRequest>(new
            {
                OperationId = ContainerContext.Current.Configuration.AppKey
            });
        }
    }
}