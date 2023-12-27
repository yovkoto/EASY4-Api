namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using MassTransit;

    public class EposConsumerBase
    {
        private readonly ICache cache;
        private readonly IMongoService mongo;
        private readonly IBus bus;

        public EposConsumerBase(IBus bus, ICache cache, IMongoService mongo)
        {
            this.bus = bus;

            this.cache = cache;

            this.mongo = mongo;
        }

        protected EposCacheItem Item { get; private set; }
    }
}
