namespace Light.Easy.Cache.Redis
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Context;
    using Microsoft.Extensions.Caching.Distributed;
    using Newtonsoft.Json;
    using StackExchange.Redis;
    using System;
    using System.Threading.Tasks;

    public class Cache : CacheBase
    {
        private readonly IDistributedCache cache;

        public Cache(IDistributedCache cache)
        {
            this.cache = cache;
        }

        public override async Task<T> GetObject<T>(string key)
        {
            var s = await this.cache.GetStringAsync(key);

            if (s != default)
            {
                return JsonConvert.DeserializeObject<T>(s);
            }

            return default;
        }

        public override async Task<T> GetObject<T>(ICacheable item)
        {
            return await this.GetObject<T>(item.Key);
        }

        public override async Task SetObject(string key, object item, int minutesExpiration = 0)
        {
            if (minutesExpiration != 0)
            {
                await this.cache.SetStringAsync(key, JsonConvert.SerializeObject(item), new DistributedCacheEntryOptions
                {
                    AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(minutesExpiration),

                    // AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(t.Expires),
                }); ;
            }
            else
            {
                await this.cache.SetStringAsync(key, JsonConvert.SerializeObject(item));
            }
        }
    }

    public abstract class CacheBase : ICache
    {
        public abstract Task<T> GetObject<T>(string key);

        public abstract Task<T> GetObject<T>(ICacheable item);

        public abstract Task SetObject(string key, object item, int minutesExpiration);
    }

    public class RedisConnectorHelper
    {
        static RedisConnectorHelper()
        {
            ConfigurationOptions options = new ConfigurationOptions
            {
                AbortOnConnectFail = false,
                SyncTimeout = 3000,
                EndPoints = { { ContainerContext.Current.Configuration.Global.Cache.connection.url } },
            };

            if (lazyConnection == null)
            {
                RedisConnectorHelper.lazyConnection = new Lazy<ConnectionMultiplexer>(() =>
                {
                    return ConnectionMultiplexer.Connect(options);
                });
            }
        }

        private static Lazy<ConnectionMultiplexer> lazyConnection;

        public static ConnectionMultiplexer Connection
        {
            get
            {
                return lazyConnection.Value;
            }
        }
    }
}
