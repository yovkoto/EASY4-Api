namespace Light.Easy.Domain.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface ICache
    {
        T GetObject<T>(string key);

        Task<bool> ExistAsync(string key);

        Task<T> GetObjectAsync<T>(string key);

        Task<T> GetObjectAsync<T>(ICacheable item);

        Task<bool> SetObjectAsyncResult(string key, object item, int minutesExpiration = 0);

        Task SetObjectAsync(string key, object item, int minutesExpiration = 0);

        Task SetObjectAsync(ICacheable item, int minutesExpiration = 0);

        Task<T> GetAndRemoveObjectAsync<T>(ICacheable item);

        Task<T> GetAndRemoveObjectAsync<T>(string key);

        Task RemoveAsync(string key);

        Task<bool> UpdateExpiryAsync(string key, int minutesExpiration = 0);

        Task Clear(string pattern);

        Task<bool> RemoveBatch(IEnumerable<string> keys);

        Task<IEnumerable<string>> GetKeys(string pattern);

        #region Hashes
        Task<bool> HashDeleteAsync(string hashKey, string key);

        Task<bool> HashDeleteAsync(string hashKey, IEnumerable<string> keys);

        Task<bool> HashExistsAsync(string hashKey, string key);

        Task<IDictionary<string, T>> HashGetAllAsync<T>(string hashKey);

        Task<T> HashGetAsync<T>(string hashKey, string key);

        Task<double> HashIncrementByAsync(string hashKey, string key, double value);

        Task<long> HashIncrementByAsync(string hashKey, string key, long value);

        Task<IEnumerable<string>> HashKeysAsync(string hashKey);

        Task<long> HashLengthAsync(string hashKey);

        Dictionary<string, T> HashScan<T>(string hashKey, string pattern, int pageSize = 10);

        Task HashSetAsync<T>(string hashKey, IDictionary<string, T> values);

        Task<bool> HashSetAsync<T>(string hashKey, string key, T value, bool nx = false);

        Task<IEnumerable<T>> HashValuesAsync<T>(string hashKey);
        #endregion
    }

    public interface ICacheHash
    {
        string DictKey { get; }
    }

    public interface ICacheable
    {
        string Key { get; }
    }

    public interface ICacheableHashItem : ICacheable
    {
        string HashMapKey { get; } // dict key
    }
}
