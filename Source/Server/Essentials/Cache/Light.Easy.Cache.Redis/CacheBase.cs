namespace Light.Easy.Cache.Redis
{
    using Light.Easy.Domain.Abstractions;
    using System.Threading.Tasks;

    public abstract class CacheBase : ICache
    {
        public abstract Task<T> GetObjectAsync<T>(string key);

        public abstract Task<T> GetObjectAsync<T>(ICacheable item);

        public abstract Task<T> GetAndRemoveObject<T>(ICacheable item);

        public abstract Task SetObjectAsync(string key, object item, int minutesExpiration);

        public abstract Task RemoveAsync(string key);
    }
}
