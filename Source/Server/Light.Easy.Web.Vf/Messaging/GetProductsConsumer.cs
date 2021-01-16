using Light.Easy.Domain.Messaging;
using Light.Easy.Domain.Web.Controllers;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Light.Easy.Web.Vf.Messaging
{
    public class GetProductsConsumer : IConsumer<GetProductsMessage>
    {
        public GetProductsConsumer() { }

        public Task Consume(ConsumeContext<GetProductsMessage> context)
        {
            throw new NotImplementedException();
        }
    }
}
