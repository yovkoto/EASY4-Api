namespace Light.Easy.Cache.Redis
{
    using Light.Easy.Domain.Abstractions;
    using System.Threading.Tasks;

    public abstract class CacheBase : ICache
    {
        public abstract Task<T> GetObject<T>(string key);

        public abstract Task<T> GetObject<T>(ICacheable item);

        public abstract Task<T> GetAndRemoveObject<T>(ICacheable item);

        public abstract Task Remove(string key);

        public abstract Task SetObject(string key, object item, int minutesExpiration);

        //public abstract Task<T> SetObject<T>(ICacheable item);

        public abstract Task SetObject(ICacheable item, int minutesExpiration);
    }
}
