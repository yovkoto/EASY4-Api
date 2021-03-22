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

        public override async Task<T> GetObject<T>(string key)
        {
            Console.WriteLine("Get cache:" + key);

            var value = await this.cache.GetStringAsync(key);

            if (value != default)
            {
                return JsonConvert.DeserializeObject<T>(value);
            }

            return default;
        }

        public override async Task Remove(string key)
        {
            await this.cache.RemoveAsync(key);
        }

        public override async Task<T> GetObject<T>(ICacheable item)
        {
            return await this.GetObject<T>(item.key);
        }

        public override async Task<T> GetAndRemoveObject<T>(ICacheable item)
        {
            var data = await this.GetObject<T>(item.key);

            await this.Remove(item.key);

            return data;
        }

        public override async Task SetObject(string key, object item, int minutesExpiration = 0)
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

        public override async Task SetObject(ICacheable item, int minutesExpiration = 0) {
            await this.SetObject(item.key, item, minutesExpiration);
        }
    }

    public abstract class CacheBase : ICache
    {
        public abstract Task<T> GetObject<T>(string key);

        public abstract Task<T> GetObject<T>(ICacheable item);

        public abstract Task<T> GetAndRemoveObject<T>(ICacheable item);

        public abstract Task Remove(string key);

        public abstract Task SetObject(string key, object item, int minutesExpiration);

        public abstract Task SetObject(ICacheable item, int minutesExpiration);
    }
}
