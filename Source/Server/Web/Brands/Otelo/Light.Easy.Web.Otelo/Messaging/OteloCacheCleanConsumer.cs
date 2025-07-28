namespace Light.Easy.Web.Otelo.Messaging
{
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Messaging.CacheClean;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using MassTransit;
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
            await this.cache.Clear(ContainerContext.Current.Configuration.AppKey.GlobalClean());
        }
    }

    public class OteloCacheCleanConsumerDefinition : BaseConsumerDefinition<OteloCacheCleanConsumer>
    {
        public OteloCacheCleanConsumerDefinition()
            : base(null, 1)
        {
        }
    }
}