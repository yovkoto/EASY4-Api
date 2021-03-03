using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using static Light.Easy.Domain.Shared.Configuration.EasyConfiguration;

namespace ConsoleTester
{
    public abstract class TesterBase
    {
        public TesterBase(string key) {
            ContainerContext.Current = new ContainerContext(new Light.Easy.Domain.Shared.Configuration.EasyConfiguration()
            {
                AppKey = key,
                
                Global = new Light.Easy.Domain.Shared.Configuration.EasyConfiguration.ContainerConfiguration()
                {
                    Cache = new Light.Easy.Domain.Shared.Configuration.EasyBus()
                    {
                        connection = new Light.Easy.Domain.Shared.Configuration.EasyInterface()
                        {
                            url = "localhost:6379"
                        }
                    },
                    Containers = new List<Light.Easy.Domain.Shared.Configuration.EasyContainer> {
                        new Light.Easy.Domain.Shared.Configuration.EasyContainer() {  }
                    }
                },
                Local = new ContainerConfiguration() { 
                    Interfaces = new List<Light.Easy.Domain.Shared.Configuration.EasyInterface>() { 
                        new Light.Easy.Domain.Shared.Configuration.EasyInterface() { 
                            id = ContainerContext.ApiBrand + "otl",
                            url = "https://devproxy-int-otelo.tradelight.net/api/brands/otelo/",
                            username = "otelo-easy",
                            password = "7AuYJnFqsM3JHRjW",
                            clientId = "otelo",
                            clientSecret = "87BZfmQ4YBvNKBvN"
                        },
                        new Light.Easy.Domain.Shared.Configuration.EasyInterface() {
                            id = ContainerContext.ApiBrand + "",
                            url = "https://devproxy-int-kabel.tradelight.net",
                            username = "PM019501",
                            password = "e7e2b4ce429709e58036f3702ac63264906b69ec"
                        }
                    }
                }
            });

            var res = NetHelper.Run(new NetRequest() { Url = NetPath.Combine("https://localhost:5005", "configuration/containers") });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                ContainerContext.Current.Configuration.Global = JsonConvert.DeserializeObject<ContainerConfiguration>(res.Raw);
            }
        }

        public abstract void Run();
    }
}
