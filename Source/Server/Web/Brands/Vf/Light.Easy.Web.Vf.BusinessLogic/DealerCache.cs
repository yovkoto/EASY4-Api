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
                this.Refresh();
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

        void Refresh()
        {
            this.epmPortfolio = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

            OperationContext context = new OperationContext
            {
                Principal = this.principal,
                Model = new Portfolio() { Market = EMarket.PUC }
            };

            this.tariffs = new List<ProductDTO>();

            //this.AddTariffsToBookable(EMarket.PUC, this.tariffs, prodRemotePUC.Data.Tariffs);

            this.cache.SetObjectAsync(this, Easy.Domain.Common.Defaults.DefaultCacheLifetime).GetAwaiter().GetResult();
        }

        /*void AddTariffsToBookable(
            EMarket market,
            List<ProductDTO> target,
            IEnumerable<BookableTariff> tariffs)
        {
            var data = tariffs.Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)).ToList();

            foreach (var d in data)
            {
                d.CreditDebitType = market == EMarket.PUC ? ECreditDebitType.postpaid : ECreditDebitType.prepaid;
                var epm = this.epmPortfolio.Products.FirstOrDefault(y => y.Id == d.Id);
            }

            target.AddRange(data);
        }*/

        /// <summary>
        /// will create a new brand object with all bookable options and tariff-hw
        /// </summary>
        /// <returns></returns>
        public BrandDTO GetBrand()
        {
            BrandDTO brand = new BrandDTO()
            {
                Id = ContainerContext.Current.Configuration.AppKey,
                Options = this.epmPortfolio.Options,
                Hardware = this.epmPortfolio.Hardware,
                Products = this.epmPortfolio.Products,
                BookableProducts = new List<ProductDTO>()
            };

            this.PrepareNewCustomerProducts(brand, this.tariffs);

            return brand;
        }

        private void PrepareNewCustomerProducts(
            BrandDTO brand,
            List<ProductDTO> tariffs)
        {
            foreach (var t in tariffs)
            {
                ProductDTO epm = this.epmPortfolio.Products.FirstOrDefault(x => x.Id == t.Id);

                if (epm != null)
                {
                    var hardware = t.Hardware;

                    hardware ??= new List<HardwareDTO>();

                    // otelo postpaid BNT is allways with SIM, but its not being delivered so add it
                    /*if (epm.CreditDebitType == ECreditDebitType.postpaid
                        && epm.BusinessCases == EBusinessCase.bnt
                        && epm.Hardware.Select(x => x.Id == HardwareClasses.SIMONLY) == null)
                    {
                        hardware.Add(new HardwareDTO()
                        {
                            Id = HardwareClasses.SIMONLY
                        });
                    }*/

                    ProductDTO prod = null;

                    if (t.CreditDebitType == ECreditDebitType.prepaid)
                    {
                        prod = new ProductDTO()
                        {
                            Id = t.Id,
                            Bookable = true,
                            CreditDebitType = t.CreditDebitType,
                            BusinessCases = EBusinessCase.bnt,
                            ActivationType = EActivationType.actDefault,
                            ActivationFee = t.ActivationFee,
                            MonthlyFee = t.MonthlyFee,
                            Options = epm.Options,
                            Hardware = new List<HardwareDTO>()
                        };

                        // is suitable for portation
                        if (t.Mnp)
                            prod.ActivationType |= EActivationType.portDefault;

                        brand.Products.Add(prod);
                        continue;
                    }

                    // iterate through hardware
                    foreach (var h in hardware)
                    {
                        prod = brand.Products.Where(x => x.Id == t.Id && x.HardwareIds.Contains(h.Id)).FirstOrDefault();

                        // product is not added, so create a new one
                        if (prod == null)
                        {
                            prod = new ProductDTO()
                            {
                                Id = t.Id,
                                Bookable = true,
                                CreditDebitType = t.CreditDebitType,
                                BusinessCases = EBusinessCase.bnt,
                                ActivationType = EActivationType.actDefault,
                                ActivationFee = t.ActivationFee,
                                MonthlyFee = t.MonthlyFee,
                                Hardware = new List<HardwareDTO>() { h }
                            };

                            // is suitable for portation
                            if (t.Mnp)
                                prod.ActivationType |= EActivationType.portDefault;

                            brand.Products.Add(prod);
                        }
                        else
                            prod.Hardware.Add(h);

                        // not given for booking of any kind in epm so
                        if (epm.BusinessCases == EBusinessCase.undefined)
                            prod.Bookable = false;
                        else
                            // add optios for this prod-hw
                            prod.Options = t.Options;

                        brand.BookableProducts.Add(prod);
                    }
                }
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
