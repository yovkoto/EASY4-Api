namespace Light.Easy.Web.Otelo.Messaging
{
    using Light.Easy.Domain.Messaging.Requests;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using MassTransit.Definition;
    using MassTransit.RabbitMqTransport;
    using RabbitMQ.Client;
    using System;
    using System.Threading.Tasks;

    public class PortfolioRequestConsumer : IConsumer<PortfolioRequest>
    {
        private readonly IBus bus;

        public PortfolioRequestConsumer(IBus bus)
        {
            this.bus = bus;
        }

        public async Task Consume(ConsumeContext<PortfolioRequest> context)
        {
            //var brandRequestId = Guid.NewGuid();

            //Console.WriteLine("otelo");
            //await this.bus.Publish<IBrandRequestSended>(new
            //{
            //    BrandRequestId = brandRequestId,
            //    BrandRequestListenerId = context.Message.ListenerId
            //});

            //var brandResponse = await this.brandService.GetByKey("otelo");

            //await this.bus.Publish<IBrandResponseReceived>(new
            //{
            //    BrandRequestId = brandRequestId,
            //    BrandRequestListenerId = context.Message.ListenerId,
            //    Brand = brandResponse
            //});
        }
    }
}
