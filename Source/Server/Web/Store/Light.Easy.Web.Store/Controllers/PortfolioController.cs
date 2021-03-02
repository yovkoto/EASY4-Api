namespace Light.Easy.Web.Store.Controllers
{
    using Light.Easy.Domain.Messaging;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Store.Consumers.Listener;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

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
            var r = await PortfolioBusRequest.Start(this.publisher, new EasyMicroserviceOperation(this.User));

            return Ok(r);
        }

        //[HttpPost]
        //public async Task<IActionResult> GetPortfolio(EasyMicroserviceOperation operation)
        //{
        //    var r = await PortfolioBusRequest.Start(this.publisher, operation);

        //    return Ok(r);
        //}

        async Task RequestPortfolio() 
        {
            await this.publisher.Publish<IPortfolioRequest>(new
            {
                OperationId = ContainerContext.Current.Configuration.AppKey
            });
        }
    }
}