namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Cache.Redis;

    public class ContainerCache : ICacheable
    {
        public string Key { get { return $"{ContainerContext.Current.Configuration.AppKey.GlobalClean()}"; } }

        public List<OsfPropertyMap> Maps { get; set; }

        private readonly ICache cache;

        public ContainerCache(ICache cache)
        {
            this.cache = cache;

            if (this.cache != null)
            {
                this.Init();
            }
        }

        void Init()
        {
            var c = this.cache.GetObject<ContainerCache>(this.Key);

            if (c == null)
            {
                this.LoadPropertyMap();
            }
            else
            {
                this.Maps = c.Maps;
            }
        }

        void LoadPropertyMap()
        {
            var epm = ContainerContext.Current.Configuration.Global.Containers.Where(x => x.Key == Containers.EPM).FirstOrDefault();

            if (epm != null)
            {
                var res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = NetPath.Combine(epm.Url, "osf/propertymap"),
                    Headers = new Dictionary<string, string>
                {
                    {Constants.HttpHeaders.Authorization, $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}"}
                },
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.Maps = JsonConvert.DeserializeObject<List<OsfPropertyMap>>(res.Raw);

                    this.Save();
                }
            }
        }

        void Save()
        {
            _ = this.cache.SetObjectAsync(this);
        }
    }
}
