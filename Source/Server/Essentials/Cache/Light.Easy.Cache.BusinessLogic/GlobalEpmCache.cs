namespace Light.Easy.Cache.BusinessLogic
{
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Security;
    using System.Net.Http;
    using static Light.Easy.Domain.Common.Constants;
    using System.Net;
    using Light.Easy.Domain.Abstractions;
    using Newtonsoft.Json;
    using Light.Easy.Domain.Common.Utils;

    public class GlobalEpmCache
    {
        private readonly ICache cache;

        private EpmCacheDTO? data;

        public GlobalEpmCache(ICache cache)
        {
            this.cache = cache;

            this.Refresh().Wait();
        }

        public string Key
        {
            get { return $"cache:epm:".GlobalClean(); }
        }

        public async Task<IEnumerable<T>> GetBrands<T>()
        {
            if (this.data == null || string.IsNullOrEmpty(this.data.BrandsRaw))
            {
                this.data = await this.Refresh();
            }

            return JsonConvert.DeserializeObject<IEnumerable<T>>(this.data.BrandsRaw);
        }

        private EpmCacheDTO Load()
        {
            EpmCacheDTO data = new EpmCacheDTO();

            EasyContainer epmBase = ContainerContext.Current.Configuration.Global.Containers.Where(connection => connection.Key == Constants.Containers.Epm).First();

            NetResult res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Get,
                Url = $"{epmBase.Url}/brand/export",
                Headers = new Dictionary<string, string>
                {
                    {
                        HttpHeaders.Authorization,
                        $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}"
                    }
                },
            });

            if (res.StatusCode == HttpStatusCode.OK)
            {
                data.BrandsRaw = res.Raw;
            }

            return data;
        }

        private async Task<EpmCacheDTO> Refresh()
        {
            var o = this.cache.GetObject<EpmCacheDTO>(this.Key);

            if (o == null || o.BrandsRaw == null)
            {
                o = this.Load();

                await this.cache.SetObjectAsync(this.Key, o);
            }

            return o;
        }
    }

    public class EpmCacheDTO
    {
        public string? BrandsRaw { get; set; }
    }
}
