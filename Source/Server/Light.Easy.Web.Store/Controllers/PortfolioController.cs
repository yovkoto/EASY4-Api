namespace Light.Easy.Web.Store.Controllers
{
    using Light.Easy.Domain.Messaging.Requests;
<<<<<<< HEAD
    using Light.Easy.Domain.Shared.Context;
=======
>>>>>>> 29cc605e94c4da19b1d2b90586f779450cea4f54
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Web.Store.Consumers.Listener;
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
            var r = (new PortfolioScheduler()).Run(this.publisher);
            //await this.RequestPortfolio();
            
            return Ok(r);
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