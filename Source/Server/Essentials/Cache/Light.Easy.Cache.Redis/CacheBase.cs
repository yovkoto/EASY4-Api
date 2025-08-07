namespace Light.Easy.Cache.Redis
{
    using Light.Easy.Domain.Abstractions;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public abstract class CacheBase : ICache
    {
        public abstract T GetObject<T>(string key);

        public abstract Task<bool> ExistAsync(string key);

        public abstract Task<T> GetObjectAsync<T>(string key);

        public abstract Task<T> GetObjectAsync<T>(ICacheable item);

        public abstract Task<bool> SetObjectAsyncResult(string key, object item, int minutesExpiration);

        public abstract Task SetObjectAsync(string key, object item, int minutesExpiration);

        public abstract Task SetObjectAsync(ICacheable item, int minutesExpiration);

        public abstract Task RemoveAsync(string key);

        // public abstract Task Remove(string key);
        public abstract Task<bool> UpdateExpiryAsync(string key, int minutesExpiration = 0);

        public abstract Task<T> GetAndRemoveObjectAsync<T>(string key);

        public abstract Task<T> GetAndRemoveObjectAsync<T>(ICacheable item);

        public abstract Task Clear(string pattern);

        public abstract Task<bool> RemoveBatch(IEnumerable<string> keys);

        public abstract Task<IEnumerable<string>> GetKeys(string pattern);

        #region Hashes
        public abstract Task<bool> HashDeleteAsync(string hashKey, string key);

        public abstract Task<bool> HashDeleteAsync(string hashKey, IEnumerable<string> keys);

        public abstract Task<bool> HashExistsAsync(string hashKey, string key);

        public abstract Task<IDictionary<string, T>> HashGetAllAsync<T>(string hashKey);

        public abstract Task<T> HashGetAsync<T>(string hashKey, string key);

        public abstract Task<double> HashIncrementByAsync(string hashKey, string key, double value);

        public abstract Task<long> HashIncrementByAsync(string hashKey, string key, long value);

        public abstract Task<IEnumerable<string>> HashKeysAsync(string hashKey);

        public abstract Task<long> HashLengthAsync(string hashKey);

        public abstract Dictionary<string, T> HashScan<T>(string hashKey, string pattern, int pageSize = 10);

        public abstract Task HashSetAsync<T>(string hashKey, IDictionary<string, T> values);

        public abstract Task<bool> HashSetAsync<T>(string hashKey, string key, T value, bool nx = false);

        public abstract Task<IEnumerable<T>> HashValuesAsync<T>(string hashKey);
        #endregion
    }
}
