namespace Light.Easy.Cache.Redis
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using StackExchange.Redis.Extensions.Core.Abstractions;


    using Light.Easy.Domain.Shared.Context;
    using Microsoft.Extensions.Caching.Distributed;
    using Newtonsoft.Json;

    public class Cache : CacheBase
    {
        private readonly IRedisDatabase cache;

        public Cache(IRedisCacheClient cache)
            => this.cache = cache.GetDbFromConfiguration();

        public Cache(IRedisDatabase db, bool dummy)
            => this.cache = db;

        public override async Task<T> GetObjectAsync<T>(string key)
            => await this.cache.GetAsync<T>(key);

        public override async Task RemoveAsync(string key)
            => await this.cache.RemoveAsync(key);

        public override async Task Refresh(string key, int minutesExpiration = 0)
        {
            if (minutesExpiration > 0)
            {
                await this.cache.UpdateExpiryAsync(key, TimeSpan.FromMinutes(Defaults.DefaultCacheLifetime));
            }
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

        public override async Task SetObjectAsync(ICacheable item, int minutesExpiration = 0)
            => await this.SetObjectAsync(item.Key, item, minutesExpiration);

        public override async Task<T> GetAndRemoveObjectAsync<T>(string key)
        {
            var data = await this.GetObjectAsync<T>(key);

            await this.RemoveAsync(key);

            return data;
        }

        public override T GetObject<T>(string key) => throw new NotImplementedException();

        public override async Task Clear(string pattern) {
            var all = await this.cache.SearchKeysAsync(pattern);
            foreach (var a in all)
                this.cache.RemoveAsync(a);
        }
    }
}
