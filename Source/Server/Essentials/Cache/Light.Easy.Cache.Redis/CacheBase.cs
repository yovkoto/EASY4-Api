namespace Light.Easy.Cache.Redis
{
    using Light.Easy.Domain.Abstractions;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public abstract class CacheBase : ICache
    {
        public abstract T GetObject<T>(string key);

        public abstract Task<T> GetObjectAsync<T>(string key);

        public abstract Task<T> GetObjectAsync<T>(ICacheable item);

        public abstract Task<bool> SetObjectAsyncResult(string key, object item, int minutesExpiration);

        public abstract Task SetObjectAsync(string key, object item, int minutesExpiration);

        public abstract Task SetObjectAsync(ICacheable item, int minutesExpiration);

        public abstract Task RemoveAsync(string key);

        //public abstract Task Remove(string key);

        public abstract Task Refresh(string key, int minutesExpiration = 0);

        public abstract Task<T> GetAndRemoveObjectAsync<T>(string key);

        public abstract Task<T> GetAndRemoveObjectAsync<T>(ICacheable item);

        public abstract Task Clear(string pattern);

        public abstract Task<IEnumerable<string>> GetKeys(string pattern);
    }
}
