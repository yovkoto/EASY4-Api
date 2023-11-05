namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Essentials.Epos.Domain.Shared;

    public class EposConsumerBase
    {
        private readonly ICache cache;

        public EposConsumerBase(ICache cache)
        {
            this.cache = cache;
        }

        protected EposCacheItem Item { get; private set; }
    }
}
