namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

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

        public List<TariffApi> apiProducts { get; set; }

        public static string globalKey
        {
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

    public class PromotionCache : ICacheable
    {
        public IEnumerable<Promotion> items { get; set; }

        private readonly EasyPrincipal principal;
        private readonly ICache cache;
        private readonly IBrandApiService apiService;

        public PromotionCache(
            IBrandApiService apiService,
            ICache cache,
            EasyPrincipal principal)
        {
            this.principal = principal;
            this.cache = cache;
            this.apiService = apiService;
        }

        public string Key
        {
            get
            {
                return $"{ContainerContext.Current.Configuration.AppKey}:delaer:promotion#{this.principal.VoId}";
            }
        }

        public IEnumerable<OptionDTO> AsOptions()
        {
            return this.items == null ? new List<OptionDTO>() : this.items.Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x)).ToList();
        }

        public async Task<IEnumerable<Promotion>> Get()
        {
            var data = await this.cache.GetObjectAsync<PromotionCache>(this.Key);

            if (data == null)
            {
                var api = await ((OteloBrandService)this.apiService).GetPromotionsAsync(new OperationContext()
                {
                    principal = this.principal,
                    model = new Portfolio()
                    {
                        market = EMarket.PUC
                    }
                });

                if (api.error == null)
                {
                    data.items = (List<Promotion>)api.GetData();

                    await this.cache.SetObjectAsync(this, Defaults.DefaultCacheLifetime);
                }
            }

            return data.items;
        }
    }
}
