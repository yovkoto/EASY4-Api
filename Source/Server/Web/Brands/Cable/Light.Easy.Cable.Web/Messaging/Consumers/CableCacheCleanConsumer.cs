namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Messaging.CacheClean;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    public class CableCacheCleanConsumer : IConsumer<ICacheCleanRequest>
    {
        private const string BrandName = "Cable";

        private readonly ICache cache;

        public CableCacheCleanConsumer(ICache cache)
        {
            this.cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task Consume(ConsumeContext<ICacheCleanRequest> context)
        {
            await this.cache.Clear(BrandName.GlobalCleanPattern());
        }
    }

    public class CableCacheCleanConsumerDefinition : BaseConsumerDefinition<CableCacheCleanConsumer>
    {
        public CableCacheCleanConsumerDefinition()
            : base(null, 1)
        {
        }
    }
}