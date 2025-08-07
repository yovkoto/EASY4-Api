namespace Light.Easy.Cache.Redis
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using StackExchange.Redis.Extensions.Core.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class Cache : CacheBase
    {
        private readonly IRedisDatabase cache;

        public Cache(IRedisClient cache)
            => this.cache = cache.GetDefaultDatabase();

        public Cache(IRedisDatabase db, bool dummy)
            => this.cache = db;

        public override async Task<T> GetObjectAsync<T>(string key)
            => await this.cache.GetAsync<T>(key);

        public override async Task RemoveAsync(string key)
            => await this.cache.RemoveAsync(key);

        public override Task<bool> UpdateExpiryAsync(string key, int minutesExpiration = 0)
        {
            return this.cache.UpdateExpiryAsync(key, minutesExpiration == 0 ? TimeSpan.FromMinutes(Defaults.DefaultCacheLifetime) : TimeSpan.FromMinutes(minutesExpiration));
        }

        public override async Task<T> GetObjectAsync<T>(ICacheable item)
            => await this.GetObjectAsync<T>(item.Key);

        public override async Task<T> GetAndRemoveObjectAsync<T>(ICacheable item)
            => await this.GetAndRemoveObjectAsync<T>(item.Key);

        public override async Task SetObjectAsync(string key, object item, int minutesExpiration = 0)
        {
            if (minutesExpiration > 0)
            {
                await this.cache.AddAsync(key, item, TimeSpan.FromMinutes(minutesExpiration));
            }
            else
            {
                await this.cache.AddAsync(key, item);
            }
        }

        public override async Task<bool> SetObjectAsyncResult(string key, object item, int minutesExpiration = 0)
        {
            if (minutesExpiration > 0)
            {
                return await this.cache.AddAsync(key, item, TimeSpan.FromMinutes(minutesExpiration));
            }
            else
            {
                return await this.cache.AddAsync(key, item);
            }
        }

        public override async Task SetObjectAsync(ICacheable item, int minutesExpiration = 0)
            => await this.SetObjectAsync(item.Key, item, minutesExpiration);

        public bool IsDefault<T>(T value)
        {
            return EqualityComparer<T>.Default.Equals(value, default(T));
        }

        public override async Task<T> GetAndRemoveObjectAsync<T>(string key)
        {
            var data = await this.GetObjectAsync<T>(key);

            if (!this.IsDefault(data))
            {
                await this.RemoveAsync(key);
            }

            return data;
        }

        public override bool ExistsAsync(string key)
        {
            var t = this.cache.ExistsAsync(key).GetAwaiter().GetResult();

            return t;
        }

        public override T GetObject<T>(string key)
        {
            var t = this.cache.GetAsync<T>(key).GetAwaiter().GetResult();
            return t;
        }

        public override async Task Clear(string pattern)
        {
            var allkeys = await this.cache.SearchKeysAsync(pattern);

            if (allkeys != null && allkeys.Count() > 0)
            {
                await this.cache.RemoveAllAsync(allkeys.ToArray());
            }
        }

        public override async Task<IEnumerable<string>> GetKeys(string pattern)
        {
            return await this.cache.SearchKeysAsync(pattern);
        }

        public override async Task<bool> RemoveBatch(IEnumerable<string> keys)
        {
            if (keys == null || keys.Count() == 0)
            {
                return false;
            }

            foreach (var key in keys)
            {
                await this.Clear(key);
            }

            return true;
        }

        #region Hashes
        public override Task<bool> HashDeleteAsync(string hashKey, string key) => this.cache.HashDeleteAsync(hashKey, key);

        public override async Task<bool> HashDeleteAsync(string hashKey, IEnumerable<string> keys)
        {
            bool result = false;
            foreach (string key in keys)
            {
                await this.cache.HashDeleteAsync(hashKey, key);
                result = true;
            }

            return result;
        }

        public override Task<bool> HashExistsAsync(string hashKey, string key) => this.cache.HashExistsAsync(hashKey, key);

        public override Task<IDictionary<string, T>> HashGetAllAsync<T>(string hashKey) => this.cache.HashGetAllAsync<T>(hashKey);

        public override Task<T> HashGetAsync<T>(string hashKey, string key) => this.cache.HashGetAsync<T>(hashKey, key);

        public override Task<double> HashIncrementByAsync(string hashKey, string key, double value) => this.cache.HashIncrementByAsync(hashKey, key, value);

        public override Task<long> HashIncrementByAsync(string hashKey, string key, long value) => this.cache.HashIncrementByAsync(hashKey, key, value);

        public override Task<IEnumerable<string>> HashKeysAsync(string hashKey) => this.cache.HashKeysAsync(hashKey);

        public override Task<long> HashLengthAsync(string hashKey) => this.cache.HashLengthAsync(hashKey);

        public override Dictionary<string, T> HashScan<T>(string hashKey, string pattern, int pageSize = 10) => this.cache.HashScan<T>(hashKey, pattern, pageSize);

        public override Task HashSetAsync<T>(string hashKey, IDictionary<string, T> values) => this.cache.HashSetAsync<T>(hashKey, values);

        public override Task<bool> HashSetAsync<T>(string hashKey, string key, T value, bool nx = false) => this.cache.HashSetAsync<T>(hashKey, key, value, nx);

        public override Task<IEnumerable<T>> HashValuesAsync<T>(string hashKey) => this.cache.HashValuesAsync<T>(hashKey);
        #endregion
    }
}
