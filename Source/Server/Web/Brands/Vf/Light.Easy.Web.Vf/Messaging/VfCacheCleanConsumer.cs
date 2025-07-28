namespace Light.Easy.Web.Vf.Messaging
{
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Messaging.CacheClean;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    public class VfCacheCleanConsumer : IConsumer<ICacheCleanRequest>
    {
        private const string BrandName = "Vf";

        private readonly ICache cache;

        public VfCacheCleanConsumer(ICache cache)
        {
            this.cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task Consume(ConsumeContext<ICacheCleanRequest> context)
        {
            await this.cache.Clear(BrandName.GlobalCleanPattern());
        }
    }

    public class VfCacheCleanConsumerDefinition : BaseConsumerDefinition<VfCacheCleanConsumer>
    {
        public VfCacheCleanConsumerDefinition()
            : base(null, 1)
        {
        }
    }
}