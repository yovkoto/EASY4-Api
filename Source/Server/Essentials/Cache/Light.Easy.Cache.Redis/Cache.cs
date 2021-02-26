using Light.Easy.Domain.Abstractions;
using Light.Easy.Domain.Shared.Context;
using Newtonsoft.Json;
using StackExchange.Redis;
using System;

namespace Light.Easy.Cache.Redis
{
    public class Cache : CacheBase
    {
        public override T GetObject<T>(string key)
        {
            var cache = RedisConnectorHelper.Connection.GetDatabase();
            var s = cache.StringGet(key);

            if (s.HasValue)
            {
                return JsonConvert.DeserializeObject<T>(System.Text.Encoding.ASCII.GetString((byte[])s));
            }

            return default;
        }

        public override T GetObject<T>(ICacheable item) {
            return this.GetObject<T>(item.key);
        }

        public override void SetObject<T>(string key, T item)
        {
            var cache = RedisConnectorHelper.Connection.GetDatabase();
            cache.StringSet(key, JsonConvert.SerializeObject(item));
        }
    }

    public abstract class CacheBase : ICache
    {
        public abstract T GetObject<T>(string key);

        public abstract T GetObject<T>(ICacheable item);

        public abstract void SetObject<T>(string key, T item);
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

            RedisConnectorHelper.lazyConnection = new Lazy<ConnectionMultiplexer>(() =>
            {
                return ConnectionMultiplexer.Connect(options);
            });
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
