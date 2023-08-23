namespace Light.Easy.Web.Vf.BusinessLogic
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Vf.Domain.Model;

    public class DealerCache : ICacheable
    {
        private readonly ICache cache;
        private readonly IBrandApiService brandApiService;
        private readonly IStoreWebService storeWebService;

        private EasyPrincipal principal;

        /// <summary>
        /// the user who intialiy created the cache.
        /// </summary>
        public string Initiator { get; set; }

        public BrandDTO epmPortfolio { get; set; }

        public List<ProductDTO> tariffs { get; set; }

        public PromotionList promotions { get; set; }

        public string Key => $"{ContainerContext.Current.Configuration.AppKey}:dealer#{this.principal.VoId}";


        public DealerCache(
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            ICache cache)
        {
            this.storeWebService = storeWebService;
            this.cache = cache;
            this.brandApiService = brandApiService;
        }

        private string GetKeyCustomer(string msisdn) => $"{ContainerContext.Current.Configuration.AppKey}:dealer:customer#{this.principal.VoId}:{MsisdnHelper.ToGermanMsisdn(msisdn)}";

        public async Task Init(EasyPrincipal principal)
        {
            this.principal = principal;

            var pc = await this.cache.GetObjectAsync<DealerCache>(this.Key);

            if (pc == null)
            {
                //this.Refresh();
            }
            else
            {
                this.Initiator = principal.Username;
                this.epmPortfolio = pc.epmPortfolio;
                this.tariffs = pc.tariffs;
                this.promotions = pc.promotions;

                await this.cache.UpdateExpiryAsync(this.Key);
            }
        }
    }

    public class CustomerCache : ICacheable
    {
        public CustomerCache(string key)
        {
            this.Key = key;
        }

        public string Key { get; }
    }
}
