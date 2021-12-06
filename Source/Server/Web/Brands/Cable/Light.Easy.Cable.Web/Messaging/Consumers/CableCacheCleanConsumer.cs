namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Messaging.CacheClean;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using MassTransit.Definition;
    using MassTransit.RabbitMqTransport;
    using RabbitMQ.Client;
    using System;
    using System.Threading.Tasks;

    public class CableCacheCleanConsumer : IConsumer<ICacheCleanRequest>
    {
        private const string brandName = "Cable";

        private readonly ICache cache;

        public CableCacheCleanConsumer(ICache cache)
        {
            this.cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task Consume(ConsumeContext<ICacheCleanRequest> context)
        {
            await this.cache.Clear(brandName.GlobalCleanPattern());
        }
    }

    public class CableCacheCleanConsumerDefinition : ConsumerDefinition<CableCacheCleanConsumer>
    {
        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<CableCacheCleanConsumer> consumerConfigurator)
        {
            if (endpointConfigurator is IRabbitMqReceiveEndpointConfigurator rabbit)
            {
                rabbit.ExchangeType = ExchangeType.Topic;
            }
        }
    }
}