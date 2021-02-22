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
