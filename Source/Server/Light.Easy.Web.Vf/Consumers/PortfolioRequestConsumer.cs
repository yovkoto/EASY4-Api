namespace Light.Easy.Web.Vf.Consumers
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.State.Brand;
    using Light.Easy.Domain.Shared.Configuration;
    using Light.Easy.Domain.Shared.Context;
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
            //var res = EasyWrapper<BrandDTO>.RunAutoAsync<BrandDTO, object>(() =>
            //{
            //    return this.RequestPortfolio();
            //},
            //null, null);

            Console.WriteLine("Consume:PortfolioRequest " + ContainerContext.Current.Configuration.AppKey);

            var brandRequestId = Guid.NewGuid();

            var listenerId = context.Message.ListenerId;

            await this.bus.Publish<IRequestSended>(new
            {
                BrandRequestId = brandRequestId,
                BrandRequestListenerId = listenerId
            });

            var brandResponse = new object(); //await brandService.GetByKey(ContainerContext.Current.Configuration.AppKey);

            await this.bus.Publish<IResponseReceived>(new
            {
                RequestId = brandRequestId,
                RequestListenerId = listenerId,
                Data = brandResponse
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
