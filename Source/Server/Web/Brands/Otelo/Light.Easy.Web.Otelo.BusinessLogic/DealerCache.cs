namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.Domain;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Model.Store;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Light.Easy.Web.Otelo.Domain.Utils;
    using Newtonsoft.Json;
    using System;
    using Serilog;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class DealerCache : ICacheable
    {
        public BrandDTO epmPortfolio { get; set; }

        public List<ProductDTO> tariffs { get; set; }

        public PromotionList promotions { get; set; }

        private readonly ICache cache;
        private readonly IBrandApiService brandApiService;
        private readonly IStoreWebService storeWebService;
        EasyPrincipal principal;

        public DealerCache(
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            ICache cache)
        {
            this.storeWebService = storeWebService;
            this.cache = cache;
            this.brandApiService = brandApiService;
        }

        public string Key
        {
            get
            {
                return $"{ContainerContext.Current.Configuration.AppKey}:dealer#{this.principal.VoId}";
            }
        }

        private string GetKeyCustomer(string msisdn) {
            return $"{ContainerContext.Current.Configuration.AppKey}:dealer:customer#{this.principal.VoId}:{MsisdnHelper.ToGermanMsisdn(msisdn)}";
        }

        public void Init(EasyPrincipal principal) {
            this.principal = principal;

            var pc = this.cache.GetObject<DealerCache>(this.Key);

            if (pc == null)
            {
                this.Refresh();
            }
            else
            {
                this.epmPortfolio = pc.epmPortfolio;
                this.tariffs = pc.tariffs;
                this.promotions = pc.promotions;
            }
        }

        void Refresh()
        {
            this.epmPortfolio = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

            OperationContext context = new OperationContext() 
            {
                principal = this.principal
            };

            context.model = new Portfolio() { market = Easy.Domain.Common.Enums.EMarket.PUC };
            var prodRemotePUC = this.brandApiService.Run<BookableProductsResponse, BookableProducts>(new BookableProductsRequest(context));
            var promPUC = this.brandApiService.Run<PromotionsResponse, PromotionList>(new PromotionsRequest(context));


            context.model = new Portfolio() { market = Easy.Domain.Common.Enums.EMarket.PUA };
            var prodRemotePUA = this.brandApiService.Run<BookableProductsResponse, BookableProducts>(new BookableProductsRequest(context));

            this.tariffs = new List<ProductDTO>();

            if (prodRemotePUC.ok)
                this.tariffs.AddRange(prodRemotePUC.data.tariffs.Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)));

            if (prodRemotePUA.ok)
                this.tariffs.AddRange(prodRemotePUA.data.tariffs.Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)));

            if (promPUC.ok)
                this.promotions = promPUC.data;

            this.cache.SetObjectAsync(this).Wait();
        }

        public BrandDTO GetBrand() {
            BrandDTO brand = new BrandDTO();

            foreach (var t in this.tariffs)
                this.ProcessProduct(brand, t);

            return brand;
        }

        public async Task<BrandDTO> GetBrandCustomer(ContractDTO contract, 
            List<Promotion> promotions)
        {
            BrandDTO brand = await this.cache.GetObjectAsync<BrandDTO>(this.GetKeyCustomer(contract.msisdn));

            if (brand != null)
                return brand;

            if (contract != null)
                foreach (var t in contract.bookableProducts)
                    this.ProcessProduct(brand, t);

            foreach (var p in promotions)
                this.ProcessPromotion(brand, p);

            await this.cache.SetObjectAsync(this.GetKeyCustomer(contract.msisdn), brand);

            return brand;
        }

        void ProcessProduct(BrandDTO brand,
            ProductDTO tariff)
        {
            var epm = this.epmPortfolio.products.Where(x => x.id == tariff.id).FirstOrDefault();

            if (epm != null)
            {
                var prod = brand.products.Where(x => x.id == tariff.id).FirstOrDefault();

                // product is not added, so create a new one
                if (prod == null)
                {
                    prod = new ProductDTO() { id = tariff.id };

                    brand.products.Add(prod);
                }

                // current bc is not present in the possible bc's 
                if ((prod.businessCases & tariff.businessCases) != tariff.businessCases)
                {
                    prod.businessCases |= tariff.businessCases;
                }

                var hardware = tariff.hardware;

                if (hardware == null)
                    hardware = new List<HardwareDTO>();

                // otelo postpaid BNT is allways with SIM, but its not being delivered so add it
                if (    tariff.creditDebitType == ECreditDebitType.postpaid 
                    &&  tariff.businessCases == EBusinessCase.bnt 
                    &&  tariff.hardware.Select(x => x.id == HardwareClasses.SIMONLY) == null)
                {
                    tariff.hardware.Add(new HardwareDTO()
                    {
                        id = HardwareClasses.SIMONLY
                    });
                }

                foreach (var h in tariff.hardware)
                {
                    foreach (var o in tariff.options)
                        h.options.Add(o);

                    prod.hardware.Add(h);
                }
            }
        }

        void ProcessPromotion(BrandDTO brand,
            Promotion promotion) { 
            
        }

        /// <summary>
        /// Herewith we determine which products for which businesscaeses are possible
        /// </summary>
        /// <param name="contract"></param>
        /// <returns></returns>
        ContractConfiguration GetConfiguration(ContractDTO contract)
        {
            var bookable = contract.bookableProducts.Select(x => MappingProfile.MapperInstance.Map<BookableTariff>(x)).ToList();
            var booked = MappingProfile.MapperInstance.Map<BookedTariff>(contract.bookedProduct);

            ContractConfiguration config = new ContractConfiguration()
            {
                //compatibility so set VVLTarif to current Tariff
                targetVvlTariff = contract.bookedProduct.id
            };

            if (bookable != null && bookable.Count() > 0)
            {
                /*
                config.TariffsSR = bookable
                    .Where(x => x.RequiresContractRenewal && x.isCurrent && !x.IncludesHardware)
                    .ToList();

                config.RemoveSubPossible = config.TariffsSR.Count > 0;
                */

                config.TariffsVVL = bookable
                    .Where(x => x.RequiresContractRenewal && x.isCurrent)
                    .ToList();
                config.TariffsVVL.ForEach(x => x.businessCase = EBusinessCase.vvl);

                config.RenewContractPossible = config.TariffsVVL.Count > 0;

                config.TariffsVVLTW = bookable
                    .Where(x => x.RequiresContractRenewal && !x.isCurrent)
                    .ToList();
                config.TariffsVVLTW.ForEach(x => x.businessCase = EBusinessCase.vvltw);

                config.RenewContractWithTariffChangePossible = config.TariffsVVLTW.Count > 0;

                config.TariffsTW = bookable
                    .Where(x => x.DoesNotRequiresContractRenewal && !x.isCurrent)
                    // todo: +nils && !x.IsCurrentBaseTariff) - not delivered by api
                    .ToList();
                config.TariffsTW.ForEach(x => x.businessCase = EBusinessCase.tw);

                config.TariffChangePossible = config.TariffsTW.Count > 0;
            }

            if (!booked.tariffChangePossible)
            {
                config.TariffChangePossible = config.RenewContractWithTariffChangePossible = false;
            }

            if (booked.changeTariffFlag)
            {
                config.RemoveSubPossible = config.RenewContractPossible = config.TariffChangePossible = config.RenewContractWithTariffChangePossible = false;
            }

            return config;
        }

        public void PrepareCustomerProducts(ContractDTO contract, List<Promotion> promotions) {
            var cfg = this.GetConfiguration(contract);

            List<ProductDTO> products = new List<ProductDTO>();

            // create a mapping prod-hw with the options linked for each buinesscase
            foreach (var t in cfg.TariffsAll)
            {
                foreach (var h in t.hardware)
                {
                    ProductDTO p = new ProductDTO()
                    {
                        id = t.id.ToString(),
                        businessCases = t.businessCase,
                        activationType = EActivationType.existingCustomer,
                        hardware = new List<HardwareDTO>() { 
                            new HardwareDTO() { 
                                id = h.hardwareClass
                            }
                        },
                        options = t.options.Select(y => MappingProfile.MapperInstance.Map<OptionDTO>(y)).ToList()
                    };

                    products.Add(p);
                };
            }

            contract.bookableProducts = products;

            this.AddPromotionsToBookable(contract, promotions);
        }

        void AddPromotionsToBookable(
            ContractDTO contract,
            List<Promotion> promotions)
        {
            if (promotions == null)
                return;

            foreach (var p in promotions)
            {
                var pepm = this.epmPortfolio.options
                    .Where(x => x.type == Easy.Domain.Common.Enums.EServiceType.promotion && x.id == p.id.ToString()).FirstOrDefault();

                /*
                if (pepm == null)
                {
                    Log.Logger.Warning($"Promotion {p.id} not in epm");
                    continue;
                }
                */
                System.Diagnostics.Trace.WriteLine("promo" + p.id);
                // if null then for all
                var criteriaTariffs = p.criteriaTariffIdentifiers ?? contract.bookableProducts.Select(x => x.id).ToList();

                foreach (var c in criteriaTariffs)
                {
                    // if null then for all
                    var criteriaHardware = p.criteriaHardware == null || p.criteriaHardware.Count() == 0 ? 
                        HardwareClasses.items.Select(x => x.id).ToList() : p.criteriaHardware;

                    foreach (var h in criteriaHardware)
                    {
                        string hardwareId = h;

                        //todo: remove later --- tempfix
                        if (hardwareId.StartsWith("*"))
                            hardwareId = "HW-I-V-" + h.Replace("*", "") + "-1";

                        //find the product+hw from the bookable list
                        var pbra = contract.bookableProducts.Where(x => x.id == c 
                            && x.hardware != null
                            && x.hardware.Count > 0
                            && x.hardware[0].id == hardwareId
                            && x.businessCases == p.BusinessCaseFromContext).FirstOrDefault();

                        if (pbra == null)
                        {
                            Log.Logger.Warning($"Promotion {p.id} bookable for product not delivered {c}");
                            continue;
                        }

                        pbra.options.Add(MappingProfile.MapperInstance.Map<OptionDTO>(p));
                        //hardware.options.Add(MappingProfile.MapperInstance.Map<OptionDTO>(p));
                    }
                }
            }
        }
    }
}
