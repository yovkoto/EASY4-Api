using Light.Easy.Domain.Shared.Configuration;
using Light.Easy.Domain.Shared.Context;
using Newtonsoft.Json;
using System.Threading.Tasks;
using StackExchange.Redis;
using System;

namespace ConsoleTester
{

    public enum ECacheType
    {
        Redis = 0
    }

    public interface ICache
    {
        Task<T> GetAndRemoveObjectAsync<T>(string key);
        Task<T> GetAndRemoveObjectAsync<T>(Light.Easy.Domain.Abstractions.ICacheable item);
        T GetObject<T>(string key);
        Task<T> GetObjectAsync<T>(Light.Easy.Domain.Abstractions.ICacheable item);
        Task<T> GetObjectAsync<T>(string key);
        Task Refresh(string key);
        Task RemoveAsync(string key);
        Task SetObjectAsync(Light.Easy.Domain.Abstractions.ICacheable item, int minutesExpiration = 0);
        Task SetObjectAsync(string key, object item, int minutesExpiration = 0);
    }

    // public abstract class CacheBase : ICache
    // {
    //     public abstract ECacheType Type { get; }

    //     public abstract T GetObject<T>(string key);

    //     public abstract void SetObject<T>(string key, T item);
    // }

    // public class CacheRedis : ICache
    // {
    //     public override ECacheType Type { get { return ECacheType.Redis; } }

    //     public override T GetObject<T>(string key)
    //     {
    //         var cache = RedisConnectorHelper.Connection.GetDatabase();
    //         var s = cache.StringGet(key);

    //         if (s.HasValue)
    //         {
    //             return JsonConvert.DeserializeObject<T>(System.Text.Encoding.ASCII.GetString((byte[])s));
    //         }

    //         return default;
    //     }

    //     public override void SetObject<T>(string key, T item)
    //     {
    //         var cache = RedisConnectorHelper.Connection.GetDatabase();
    //         cache.StringSet(key, JsonConvert.SerializeObject(item));
    //     }
    // }

    // public class RedisConnectorHelper
    // {
    //     static RedisConnectorHelper()
    //     {
    //         ConfigurationOptions options = new ConfigurationOptions
    //         {
    //             AbortOnConnectFail = false,
    //             SyncTimeout = 3000,
    //             EndPoints = { { ContainerContext.Current.Configuration.Global.Cache.connection.url } },
    //         };

    //         RedisConnectorHelper.lazyConnection = new Lazy<ConnectionMultiplexer>(() =>
    //         {
    //             return ConnectionMultiplexer.Connect(options);
    //         });
    //     }

    //     private static Lazy<ConnectionMultiplexer> lazyConnection;

    //     public static ConnectionMultiplexer Connection
    //     {
    //         get
    //         {
    //             return lazyConnection.Value;
    //         }
    //     }
    // }

    // public class TesterCache : TesterBase
    // {
    //     public TesterCache() : base("cache") { }

    //     public override Task Run()
    //     {
    //         ContainerContext.Current = new ContainerContext(new Light.Easy.Domain.Shared.Configuration.EasyConfiguration()
    //         {
    //             Global = new Light.Easy.Domain.Shared.Configuration.EasyConfiguration.ContainerConfiguration()
    //             {
    //                 Cache = new Light.Easy.Domain.Shared.Configuration.EasyBus()
    //                 {
    //                     connection = new Light.Easy.Domain.Shared.Configuration.EasyInterface()
    //                     {
    //                         url = "localhost:6379"
    //                     }
    //                 }
    //             }
    //         });

    //         CacheRedis r = new CacheRedis();

    //         EasyBus b = new EasyBus() { connection = new EasyInterface() { url = "aaaa" } };

    //         r.SetObject<EasyBus>("blabla", b);

    //         var o = r.GetObject<EasyBus>("blabla");

    //         Console.WriteLine("Cache:" + o.connection);
    //     }
    // }

}
