using Light.Easy.Brand.Abstractions;
using Light.Easy.Domain.Messaging.Abstractions;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Light.Easy.Web.Otelo.Messaging
{
    public class CustomerLoginConsumerInner : IConsumer<ICustomerLoginRequest>
    {
        private readonly IBus bus;
        private readonly IBrandContainerService brandService;

        public CustomerLoginConsumerInner(IBus bus, IBrandContainerService brandService) {
            this.bus = bus;
            this.brandService = brandService;
        }

        public Task Consume(ConsumeContext<ICustomerLoginRequest> context)
        {
            throw new NotImplementedException();
        }
    }
}
