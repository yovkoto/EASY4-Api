namespace Light.Easy.Epos.BusinessLogic
{
    using Amazon.Runtime.Internal.Util;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class EposConsumerBase
    {
        protected readonly Easy.Domain.Abstractions.ICache cache;
        protected readonly IMongoService mongo;
        protected readonly IBus bus;
        protected readonly ILogger<EposConsumerBase> logger;

        public EposConsumerBase(IBus bus, Easy.Domain.Abstractions.ICache cache, IMongoService mongo, ILogger<EposConsumerBase> logger)
        {
            this.bus = bus;

            this.cache = cache;

            this.mongo = mongo;

            this.logger = logger;
        }

        protected EposCacheItem Item { get; private set; }
    }
}
