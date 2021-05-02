namespace Light.Easy.Unity.Web.Messaging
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

    public class UnityCacheCleanConsumer : IConsumer<ICacheCleanRequest>
    {
        private const string brandName = "Unity";

        private readonly ICache cache;

        public UnityCacheCleanConsumer(ICache cache)
        {
            this.cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task Consume(ConsumeContext<ICacheCleanRequest> context)
        {
            await this.cache.Clear(brandName.GlobalCleanPattern());
        }
    }

    public class UnityCacheCleanConsumerDefinition : ConsumerDefinition<UnityCacheCleanConsumer>
    {
        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<UnityCacheCleanConsumer> consumerConfigurator)
        {
            if (endpointConfigurator is IRabbitMqReceiveEndpointConfigurator rabbit)
            {
                rabbit.ExchangeType = ExchangeType.Topic;
            }
        }
    }
}