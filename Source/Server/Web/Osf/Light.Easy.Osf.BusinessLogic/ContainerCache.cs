namespace Light.Easy.Osf.BusinessLogic
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class ContainerCache : ICacheable
    {
        private readonly ICache cache;

        public ContainerCache(ICache cache)
        {
            this.cache = cache;

            if (this.cache != null)
            {
                this.Init();
            }
        }

        public string Key
        {
            get { return $"{ContainerContext.Current.Configuration.AppKey.GlobalClean()}"; }
        }

        public List<OsfPropertyMap> Maps { get; set; }

        public List<ProductDTO> Products { get; set; }

        public List<HardwareDTO> Hardware { get; set; }

        public List<OptionsGroupedByBrand> Options { get; set; }

        public List<ProductHardwareOption> OptionMaps { get; set; }

        private void Init()
        {
            var c = this.cache.GetObject<ContainerCache>(this.Key);

            if (c == null || c.Maps == null || c.Hardware == null || c.Products == null || c.Options == null || c.OptionMaps == null)
            {
                this.LoadData();
            }
            else
            {
                this.Maps = c.Maps;
                this.Hardware = c.Hardware;
                this.OptionMaps = c.OptionMaps;
                this.Options = c.Options;
                this.Products = c.Products;
            }
        }

        private void LoadData()
        {
            var epm = ContainerContext.Current.Configuration.Global.Containers.Where(x => x.Key == Containers.Epm).FirstOrDefault();

            if (epm != null)
            {
                var res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = NetPath.Combine(epm.Url, "osf/propertymap"),
                    Headers = new Dictionary<string, string>
                    {
                        { Constants.HttpHeaders.Authorization, $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}" }
                    },
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.Maps = JsonConvert.DeserializeObject<List<OsfPropertyMap>>(res.Raw);
                }

                res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = NetPath.Combine(epm.Url, "osf/optionmap"),
                    Headers = new Dictionary<string, string>
                    {
                        { Constants.HttpHeaders.Authorization, $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}" }
                    },
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.OptionMaps = JsonConvert.DeserializeObject<List<ProductHardwareOption>>(res.Raw);
                }

                res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = NetPath.Combine(epm.Url, "hardware/list"),
                    Headers = new Dictionary<string, string>
                    {
                        { Constants.HttpHeaders.Authorization, $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}" }
                    },
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.Hardware = JsonConvert.DeserializeObject<List<HardwareDTO>>(res.Raw);
                }

                res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = NetPath.Combine(epm.Url, "option/list"),
                    Headers = new Dictionary<string, string>
                    {
                        { Constants.HttpHeaders.Authorization, $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}" }
                    },
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.Options = JsonConvert.DeserializeObject<List<OptionsGroupedByBrand>>(res.Raw);
                }

                res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = NetPath.Combine(epm.Url, "product/list"),
                    Headers = new Dictionary<string, string>
                    {
                        { Constants.HttpHeaders.Authorization, $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}" }
                    },
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.Products = JsonConvert.DeserializeObject<List<ProductDTO>>(res.Raw);
                }

                this.Save();
            }
        }

        private void Save()
        {
            _ = this.cache.SetObjectAsync(this, (int)(System.DateTime.Today.AddHours(24) - System.DateTime.Now).TotalMinutes);
        }
    }
}
