namespace Light.Easy.Web.Otelo.Messaging
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Messaging.CacheClean;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using MassTransit.Definition;
    using MassTransit.RabbitMqTransport;
    using RabbitMQ.Client;
    using System;
    using System.Threading.Tasks;

    public class OteloCacheCleanConsumer : IConsumer<ICacheCleanRequest>
    {
        private readonly ICache cache;

        public OteloCacheCleanConsumer(ICache cache)
        {
            this.cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task Consume(ConsumeContext<ICacheCleanRequest> context)
        {
            await System.Console.Out.WriteLineAsync("Otelo");
        }
    }

    public class OteloCacheCleanConsumerDefinition : ConsumerDefinition<OteloCacheCleanConsumer>
    {
        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<OteloCacheCleanConsumer> consumerConfigurator)
        {
            if (endpointConfigurator is IRabbitMqReceiveEndpointConfigurator rabbit)
            {
                rabbit.ExchangeType = ExchangeType.Topic;
            }
        }
    }
}