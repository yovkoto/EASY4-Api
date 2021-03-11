namespace ConsoleTester
{
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using static Light.Easy.Domain.Shared.Configuration.EasyConfiguration;
    using Light.Easy.Cache.Redis;
    using Microsoft.Extensions.Caching.StackExchangeRedis;
    using StackExchange.Redis;
    using System.Threading.Tasks;
    using System;
    using static Light.Easy.Domain.Common.Constants;
    using static System.Net.Mime.MediaTypeNames;
    using System.Reflection;
    using Light.Easy.Domain.Common;

    public abstract class TesterBase
    {
        public readonly string path;

        public TesterBase(string key) {
            path = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);

            ContainerContext.Current = new ContainerContext(new Light.Easy.Domain.Shared.Configuration.EasyConfiguration()
            {
                AppKey = key,
                Properties = new Dictionary<string, string>() {
                    { Constants.ConfigurationProperties.DefaultFirstname, "Jon" },
                    { Constants.ConfigurationProperties.DefaultSurname, "Bovi" },
                    { Constants.ConfigurationProperties.DefaultTariff, "55" },
                },
                Global = new Light.Easy.Domain.Shared.Configuration.EasyConfiguration.ContainerConfiguration()
                {
                    Cache = new Light.Easy.Domain.Shared.Configuration.EasyCacheConfiguration()
                    {
                        Connection = new Light.Easy.Domain.Shared.Configuration.EasyConnection()
                        {
                            Url = "localhost:6379"
                        }
                    },
                    Containers = new List<Light.Easy.Domain.Shared.Configuration.EasyContainer> {
                        new Light.Easy.Domain.Shared.Configuration.EasyContainer() {  }
                    },
                },
                Local = new ContainerConfiguration() {
                    /*
                        MAGMA API User Credential - INT
                        API-User: otelo-easy
                        Password: 7AuYJnFqsM3JHRjW
                        Client_ID: otelo-easy
                        Client_Secret: sxUtTU6NvUbTFzSS

                        MAGMA API User Credential - STAGE
                        API-User: otelo-easy
                        Password: oy9TKQn4RgJjGDwp

                        Client_ID: otelo-easy
                        Client_Secret: NhZaLmeS45SzzKMc

                        Now:
                            username = "otelo-easy",
                            password = "7AuYJnFqsM3JHRjW",
                            clientId = "otelo",
                            clientSecret = "87BZfmQ4YBvNKBvN"

                    */
                    Interfaces = new List<Light.Easy.Domain.Shared.Configuration.EasyConnection>() { 
                        key == BrandKeys.Otelo ? 
                        new Light.Easy.Domain.Shared.Configuration.EasyConnection() { 
                            Id = ContainerContext.ApiBrand,
                            Url = "https://devproxy-int-otelo.tradelight.net/api/brands/otelo/",
                            Username = "otelo-easy",
                            Password = "7AuYJnFqsM3JHRjW",
                            ClientId = "otelo-easy",
                            ClientSecret = "sxUtTU6NvUbTFzSS"
                        }
                        :
                        new Light.Easy.Domain.Shared.Configuration.EasyConnection() {
                            Id = ContainerContext.ApiBrand,
                            Url = "https://devproxy-int-kabel.tradelight.net",
                            Username = "PM019501",
                            Password = "e7e2b4ce429709e58036f3702ac63264906b69ec"
                        }
                    }
                }
            });

            var res = NetHelper.Run(new NetRequest() { Url = NetPath.Combine("https://localhost:5005", "configuration/containers") });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                ContainerContext.Current.Configuration.Global = JsonConvert.DeserializeObject<ContainerConfiguration>(res.Raw);
            }


            //var cache = new Cache(new RedisCache(new RedisCacheOptions()
            //{
            //    ConfigurationOptions = new ConfigurationOptions()
            //    {
            //        AbortOnConnectFail = false,
            //        SyncTimeout = 3000,
            //        EndPoints = { { ContainerContext.Current.Configuration.Global.Cache.connection.url } }
            //    }
            //}));

            //Task.Run(async () =>
            //{
            //    string key = "otelo:auth#99999999-004:491723120289";

            //    try
            //    {
            //        await cache.SetObject(key, "bbb", 10);
            //    }
            //    catch (Exception ex) { 
                    
            //    }
            //    var aa = await cache.GetObject<string>(key);
            //    Console.WriteLine("a:" + aa);
            //}).Wait();

        }

        public abstract Task Run();
    }
}
