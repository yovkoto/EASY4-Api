namespace Light.Easy.Cache.Redis
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Context;
    using Microsoft.Extensions.Caching.Distributed;
    using Newtonsoft.Json;

    public class Cache : CacheBase
    {
        private readonly IDistributedCache cache;

        public Cache(IDistributedCache cache)
        {
            Console.WriteLine("Cache init for" + ContainerContext.Current.Configuration.AppKey);

            this.cache = cache;
        }

        public override async Task<T> GetObjectAsync<T>(string key)
        {
            Console.WriteLine("Get cache:" + key);

            var value = await this.cache.GetStringAsync(key);

            if (value != default)
            {
                return JsonConvert.DeserializeObject<T>(value);
            }

            return default;
        }

        public override T GetObject<T>(string key)
        {
            Console.WriteLine("Get cache:" + key);

            var value = this.cache.GetString(key);

            if (value != default)
            {
                return JsonConvert.DeserializeObject<T>(value);
            }

            return default;
        }

        public override async Task RemoveAsync(string key)
        {
            await this.cache.RemoveAsync(key);
        }

        public override async Task Refresh(string key)
        {
            await this.cache.RefreshAsync(key);
        }

        public override async Task<T> GetObjectAsync<T>(ICacheable item)
        {
            return await this.GetObjectAsync<T>(item.Key);
        }

        public override async Task<T> GetAndRemoveObjectAsync<T>(ICacheable item)
        {
            var data = await this.GetObjectAsync<T>(item.Key);

            await this.RemoveAsync(item.Key);

            return data;
        }

        public override async Task SetObjectAsync(string key, object item, int minutesExpiration = 0)
        {
            Console.WriteLine("Set cache:" + key);

            if (minutesExpiration > 0)
            {
                await this.cache.SetStringAsync(key, JsonConvert.SerializeObject(item), new DistributedCacheEntryOptions
                {
                    AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(minutesExpiration),
                });
            }
            else
            {
                await this.cache.SetStringAsync(key, JsonConvert.SerializeObject(item));
            }
        }

        public override async Task SetObjectAsync(ICacheable item, int minutesExpiration = 0)
        {
            await this.SetObjectAsync(item.Key, item, minutesExpiration);
        }

        public override async Task<T> GetAndRemoveObjectAsync<T>(string key)
        {
            var data = await this.GetObjectAsync<T>(key);

            await this.RemoveAsync(key);

            return data;
        }
    }
}
