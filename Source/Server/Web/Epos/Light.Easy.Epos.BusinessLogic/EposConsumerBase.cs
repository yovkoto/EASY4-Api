namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Essentials.Epos.Domain.Shared;

    public class EposConsumerBase
    {
        private readonly ICache cache;
        private readonly IMongoService mongo;

        public EposConsumerBase(ICache cache, IMongoService mongo)
        {
            this.cache = cache;

            this.mongo = mongo;
        }

        protected EposCacheItem Item { get; private set; }
    }
}
