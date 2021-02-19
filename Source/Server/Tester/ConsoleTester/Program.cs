using Light.Easy.Domain.Shared.Configuration;
using Light.Easy.Domain.Shared.Context;
using System;

namespace ConsoleTester
{
    class Program
    {
        static void Main(string[] args)
        {
            ContainerContext.Current = new ContainerContext(new Light.Easy.Domain.Shared.Configuration.EasyConfiguration() { 
                Global = new Light.Easy.Domain.Shared.Configuration.EasyConfiguration.GlobalContainerConfiguration() { 
                    Redis = new Light.Easy.Domain.Shared.Configuration.EasyBus() { 
                        connection = new Light.Easy.Domain.Shared.Configuration.EasyInterface() { 
                            url = "localhost:6379"
                        }
                    }
                }
            });

            CacheRedis r = new CacheRedis();

            EasyBus b = new EasyBus() { connection = new EasyInterface() { url = "aaaa" } };

            r.SetObject<EasyBus>("blabla", b);

            var o = r.GetObject<EasyBus>("blabla");

            Console.WriteLine("Cache:" + o.connection);
        }
    }
}
