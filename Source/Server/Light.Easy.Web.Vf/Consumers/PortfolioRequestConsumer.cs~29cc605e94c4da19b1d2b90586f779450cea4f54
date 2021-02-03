namespace Light.Easy.Web.Vf.Consumers
{
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Requests.Brand;
    using Light.Easy.Store.DataAccess.Abstractions;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using MassTransit.Definition;
    using MassTransit.RabbitMqTransport;
    using RabbitMQ.Client;
    using System;
    using System.Threading.Tasks;

    public class PortfolioRequestConsumer : IConsumer<PortfolioRequest>
    {
        const string BRAND_NAME = "vf";

        private readonly IBus bus;
        private readonly IBrandService brandService;

        public PortfolioRequestConsumer(IBus bus, IBrandService brandService)
        {
            this.bus = bus;
            this.brandService = brandService;
        }

        public async Task Consume(ConsumeContext<PortfolioRequest> context)
        {
            var brandRequestId = Guid.NewGuid();
            var listenerId = context.Message.ListenerId;

            Console.WriteLine("vodafone");

            await this.bus.Publish<IBrandRequestSended>(new
            {
                BrandRequestId = brandRequestId,
                BrandRequestListenerId = listenerId
            });

            var brandResponse = await brandService.GetByKey(BRAND_NAME);

            await this.bus.Publish<IBrandResponseReceived>(new
            {
                BrandRequestId = brandRequestId,
                BrandRequestListenerId = listenerId,
                Brand = brandResponse
            });
        }
    }

    public class PortfolioRequestConsumerDefinition :
       ConsumerDefinition<PortfolioRequestConsumer>
    {
        public PortfolioRequestConsumerDefinition()
        {
            this.EndpointName = this.GetType().FullName;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<PortfolioRequestConsumer> consumerConfigurator)
        {
            if (endpointConfigurator is IRabbitMqReceiveEndpointConfigurator rabbit)
            {
                rabbit.AutoDelete = true;
                rabbit.Durable = true;
                rabbit.ExchangeType = ExchangeType.Topic;
            }
        }
    }
}
