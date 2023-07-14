namespace Light.Easy.Dsl.Web.Messaging
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Messaging.CacheClean;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using MassTransit.Definition;
    using MassTransit.RabbitMqTransport;
    using RabbitMQ.Client;

    public class DslCacheCleanConsumer : IConsumer<ICacheCleanRequest>
    {
        private const string brandName = "Dsl";

        private readonly ICache cache;

        public DslCacheCleanConsumer(ICache cache)
        {
            this.cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task Consume(ConsumeContext<ICacheCleanRequest> context)
        {
            await this.cache.Clear(brandName.GlobalCleanPattern());
        }
    }

    public class DslCacheCleanConsumerDefinition : ConsumerDefinition<DslCacheCleanConsumer>
    {
        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<DslCacheCleanConsumer> consumerConfigurator)
        {
            if (endpointConfigurator is IRabbitMqReceiveEndpointConfigurator rabbit)
            {
                rabbit.ExchangeType = ExchangeType.Topic;
            }
        }
    }
}