namespace Light.Easy.Web.Store.Controllers
{
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.State.Listener;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Controllers;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System;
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
            var listenerId = Guid.NewGuid();

            await this.publisher.Publish<INotifyListener>(new
            {
                ListenerId = listenerId
            });

            await this.publisher.Publish<PortfolioRequest>(new
            {
                ListenerId = listenerId,
                //OperationId = ContainerContext.Current.Configuration.AppKey
            });

            return Ok();
        }
    }
}