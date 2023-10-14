namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;

    public class EposConsumerBase
    {
        public EposConsumerBase(ICache cache)
        {
            this.Cache = new EposCache(cache);
        }

        protected EposCache Cache { get; private set; }
    }
}
