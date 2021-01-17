using Light.Easy.Domain.Messaging;
using Light.Easy.Domain.Messaging.Requests;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Web.Controllers;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Light.Easy.Web.Otelo.Messaging
{
    public class PortfolioRequestConsumer : IConsumer<PortfolioRequest>
    {
        public PortfolioRequestConsumer() { }

        public Task Consume(ConsumeContext<PortfolioRequest> context)
        {
            System.Diagnostics.Trace.WriteLine("consume portfolio for : " + ContainerContext.Current.Configuration.AppKey);
            return null;
        }
    }
}
