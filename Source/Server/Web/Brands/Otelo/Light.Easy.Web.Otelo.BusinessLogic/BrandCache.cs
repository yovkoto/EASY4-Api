using Light.Easy.Domain.Abstractions;
using Light.Easy.Domain.Common;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Utils;
using Light.Easy.Web.Otelo.Domain.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static Light.Easy.Domain.Common.Constants;

namespace Light.Easy.Web.Otelo.BusinessLogic
{
    public class BrandCache : ICacheable
    {
        public string Key => $"{ContainerContext.Current.Configuration.AppKey}:brandPortfolio";

        private readonly ICache cache;

        public BrandCache(ICache cache)
        {
            this.cache = cache;
        }

        public async Task Init()
        {
            var br = await this.cache.GetObjecAsynct<BrandDTO>(this);

            if (br == null)
            {
                br = this.LoadEpm();

                await this.cache.SetObjectAsync(this.Key, br);
            }
        }

        BrandDTO LoadEpm()
        {
            var res = NetHelper.Run(new NetRequest()
            {
                Url = NetPath.Combine(ContainerContext.Current.Configuration.GetContainer(Containers.EPM).Url, "brand/single", ContainerContext.Current.Configuration.AppKey)
            });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return JsonConvert.DeserializeObject<BrandDTO>(res.Raw);
            }
            else
                ContainerContext.Current.errors.Add(new Easy.Domain.Shared.Error.EasyException(Constants.ErrorCodes.Brand.EpmProductsMissing));

            return null;
        }
    }

    public class PortfolioCache : ICacheable 
    { 
        public BrandDTO brand { get; set; }

        public List<TariffApi> products { get; set; }

        public static string globalKey {
            get
            {
                return $"{ContainerContext.Current.Configuration.AppKey}:global";
            }
        }

        public string Key
        {
            get
            {
                return PortfolioCache.globalKey;
            }
        }
    }
}
