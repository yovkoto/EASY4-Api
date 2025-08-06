namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.EPM.Domain;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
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

        public string Key => SKey;

        private static string SKey => $"{ContainerContext.Current.Configuration.AppKey.GlobalClean()}";

        public HashSet<OsfPropertyMap> Maps { get; set; }

        public HashSet<ProductDTO> Products { get; set; }

        public HashSet<BrandDTO> Brands { get; set; }

        public HashSet<HardwareGroupedByKeyAndBrand> Hardware { get; set; }

        public HashSet<OptionDTO> Options { get; set; }

        public HashSet<ProductHardwareOption> OptionMaps { get; set; }

        public RvnModel Rvn { get; set; }

        public static async Task<bool> NeedReloadAsync(ICache cache) => await cache.ExistAsync(SKey);

        private void Init()
        {
            var c = this.cache.GetObject<ContainerCache>(this.Key);

            if (c == null || c.Maps == null || c.Hardware == null || c.Products == null || c.Options == null || c.OptionMaps == null || c.Rvn == null || c.Brands == null)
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
                this.Rvn = c.Rvn;
                this.Brands = c.Brands;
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
                    Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem())
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.Maps = JsonConvert.DeserializeObject<HashSet<OsfPropertyMap>>(res.Raw);
                }

                res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = NetPath.Combine(epm.Url, "osf/optionmap"),
                    Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem())
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.OptionMaps = JsonConvert.DeserializeObject<HashSet<ProductHardwareOption>>(res.Raw);
                }


                res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = NetPath.Combine(epm.Url, "brand/list"),
                    Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem())
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.Brands = JsonConvert.DeserializeObject<HashSet<BrandDTO>>(res.Raw);
                }

                res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = NetPath.Combine(epm.Url, "hardware/list"),
                    Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem())
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.Hardware = JsonConvert.DeserializeObject<HashSet<HardwareGroupedByKeyAndBrand>>(res.Raw);
                }

                res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = NetPath.Combine(epm.Url, "option/list"),
                    Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem())
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.Options = JsonConvert.DeserializeObject<HashSet<OptionDTO>>(res.Raw);
                }

                res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = NetPath.Combine(epm.Url, "product/list"),
                    Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem())
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.Products = JsonConvert.DeserializeObject<HashSet<ProductDTO>>(res.Raw);
                }

                res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = NetPath.Combine(epm.Url, "rvn/export"),
                    Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem())
                });

                if (res.StatusCode == HttpStatusCode.OK)
                {
                    this.Rvn = JsonConvert.DeserializeObject<RvnModel>(res.Raw);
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
