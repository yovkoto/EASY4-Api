namespace Light.Easy.Web.Otelo.Messaging
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Messaging.Abstractions;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    public class CustomerLoginConsumerInner : IConsumer<ICustomerLoginRequest>
    {
        private readonly IBus bus;
        private readonly IBrandContainerService brandService;

        public CustomerLoginConsumerInner(
            IBus bus,
            IBrandContainerService brandService)
        {
            this.bus = bus;
            this.brandService = brandService;
        }

        public Task Consume(ConsumeContext<ICustomerLoginRequest> context)
        {
            throw new NotImplementedException();
        }
    }
}
