namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;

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
