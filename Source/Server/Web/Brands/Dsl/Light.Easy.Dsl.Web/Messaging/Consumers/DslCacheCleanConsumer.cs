namespace Light.Easy.Dsl.Web.Messaging
{
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Messaging.CacheClean;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    public class DslCacheCleanConsumer : IConsumer<ICacheCleanRequest>
    {
        private const string BrandName = "Dsl";

        private readonly ICache cache;

        public DslCacheCleanConsumer(ICache cache)
        {
            this.cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task Consume(ConsumeContext<ICacheCleanRequest> context)
        {
            await this.cache.Clear(BrandName.GlobalCleanPattern());
        }
    }

    public class DslCacheCleanConsumerDefinition : BaseConsumerDefinition<DslCacheCleanConsumer>
    {
        public DslCacheCleanConsumerDefinition()
            : base(null, 1)
        {
        }
    }
}