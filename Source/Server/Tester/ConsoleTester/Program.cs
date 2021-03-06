namespace ConsoleTester
{
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Shared.Context;
    using Microsoft.Extensions.Caching.StackExchangeRedis;
    using Newtonsoft.Json;
    using StackExchange.Redis;
    using System;

    class Program
    {
        static void Main(string[] args)
        {
            JsonConvert.DefaultSettings = () => new JsonSerializerSettings
            {
                //Formatting = Formatting.Indented,
                //TypeNameHandling = TypeNameHandling.Objects,
                NullValueHandling = NullValueHandling.Ignore
            };

            ConfigurationOptions options = new ConfigurationOptions
            {
                AbortOnConnectFail = true,
                SyncTimeout = 3000,
                EndPoints = {
                    { "127.0.0.1:6379" } // or 127.0.0.1 if we run Tester in same docker container like redis we can set "redis" as hostname i think ?
                },
            };

            var con = ConnectionMultiplexer.Connect(options);


RunAgain:

            Console.WriteLine("Press enter to step in");
            Console.ReadLine();
            
            //(new CableTester()).Run();

            (new OteloTester()).Run();

            goto RunAgain;
        }
    }
}
