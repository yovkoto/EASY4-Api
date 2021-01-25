using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Light.Easy.Domain.Messaging;
using Light.Easy.Domain.Messaging.Requests;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Web.Controllers;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;

namespace Light.Easy.Web.Store.Controllers
{
    [Route("/")]
    public class PortfolioController : ApiController
    {
        readonly ILogger<PortfolioController> logger;
        private readonly IBus publisher;
        //readonly IPublishEndpoint publisher;

        public PortfolioController(IBus publisher)
        {
            //this.logger = logger;
          this.publisher = publisher;
        }

        public async Task<IActionResult> Index()
        {
            await this.RequestPortfolio();

            return Ok();
        }

        async Task RequestPortfolio()
        {
            await this.publisher.Publish<PortfolioRequest>(new PortfolioRequest(ContainerContext.Current.Configuration.AppKey));
        }
    }
}