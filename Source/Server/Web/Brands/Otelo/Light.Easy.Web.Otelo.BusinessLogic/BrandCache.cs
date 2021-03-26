<<<<<<< HEAD
﻿using Light.Easy.Brand.Abstractions;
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
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Light.Easy.Domain.Common.Constants;

namespace Light.Easy.Web.Otelo.BusinessLogic
{
    //public class BrandCache : ICacheable
    //{
    //    public string Key => $"{ContainerContext.Current.Configuration.AppKey}:brandPortfolio";

    //    private readonly ICache cache;

    //    public BrandCache(ICache cache)
    //    {
    //        this.cache = cache;
    //    }

    //    public async Task Init()
    //    {
    //        var br = await this.cache.GetObjecAsynct<BrandDTO>(this);

    //        if (br == null)
    //        {
    //            br = this.LoadEpm();

    //            await this.cache.SetObjectAsync(this.Key, br);
    //        }
    //    }

    //    BrandDTO LoadEpm()
    //    {
    //        var res = NetHelper.Run(new NetRequest()
    //        {
    //            Url = NetPath.Combine(ContainerContext.Current.Configuration.GetContainer(Containers.EPM).Url, "brand/single", ContainerContext.Current.Configuration.AppKey)
    //        });

    //        if (res.StatusCode == System.Net.HttpStatusCode.OK)
    //        {
    //            return JsonConvert.DeserializeObject<BrandDTO>(res.Raw);
    //        }
    //        else
    //            ContainerContext.Current.errors.Add(new Easy.Domain.Shared.Error.EasyException(Constants.ErrorCodes.Brand.EpmProductsMissing));

    //        return null;
    //    }
    //}

    public class DealerCache : ICacheable
=======
﻿namespace Light.Easy.Web.Otelo.BusinessLogic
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
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6
    {
        public BrandDTO epmPortfolio { get; set; }

        public List<ProductDTO> tariffs { get; set; }

        public PromotionList promotions { get; set; }

        private readonly EasyPrincipal principal;
        private readonly ICache cache;
        private readonly IBrandApiService brandApiService;
        private readonly IStoreWebService storeWebService;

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

        public void Init(EasyPrincipal principal,
            bool force = false) {
            var pc = this.cache.GetObjectAsync<DealerCache>(this);

            if (pc == null || force)
            {
                this.Refresh();
            }
            else
<<<<<<< HEAD
=======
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
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6
            {
                this.tariffs = pc.Result.tariffs;
                this.promotions = pc.Result.promotions;
                this.epmPortfolio = pc.Result.epmPortfolio;
            }
        }

        void Refresh()
        {
            this.epmPortfolio = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

            OperationContext context = new OperationContext() 
            {
                principal = this.principal
            };

<<<<<<< HEAD
            context.model = new Portfolio() { market = Easy.Domain.Common.Enums.EMarket.PUC };
            var prodRemotePUC = this.brandApiService.Run<BookableProductsResponse, BookableProducts>(new BookableProductsRequest(context));
            var promPUC = this.brandApiService.Run<PromotionsResponse, PromotionList>(new PromotionsRequest(context));
=======
    public class PromotionCache : ICacheable
    {
        public IEnumerable<Promotion> items { get; set; }
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6

            context.model = new Portfolio() { market = Easy.Domain.Common.Enums.EMarket.PUA };
            var prodRemotePUA = this.brandApiService.Run<BookableProductsResponse, BookableProducts>(new BookableProductsRequest(context));

<<<<<<< HEAD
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
=======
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
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6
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

            foreach(var p in promotions)


            await this.cache.SetObjectAsync(this.GetKeyCustomer(contract.msisdn), brand);

            return brand;
        }

<<<<<<< HEAD
        void ProcessProduct(BrandDTO brand,
            ProductDTO tariff)
        {
            var epm = this.epmPortfolio.products.Where(x => x.id == tariff.id).FirstOrDefault();
=======
        public async Task<IEnumerable<Promotion>> Get()
        {
            var data = await this.cache.GetObjectAsync<PromotionCache>(this.Key);
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6

            // if not in epm stop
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
<<<<<<< HEAD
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
=======
                    principal = this.principal,
                    model = new Portfolio()
                    {
                        market = EMarket.PUC
                    }
                });
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6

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
                config.TariffsSR = bookable
                    .Where(x => x.RequiresContractRenewal && x.isCurrent && !x.IncludesHardware)
                    .ToList();

                config.RemoveSubPossible = config.TariffsSR.Count > 0;

                config.TariffsVVL = bookable
                    .Where(x => x.RequiresContractRenewal && x.isCurrent)
                    .ToList();
                config.TariffsVVL.ForEach(x => x.businessCase = EBusinessCase.vvl);

                config.RenewContractPossible = config.TariffsVVL.Count > 0;

                config.TariffsVVLTW = bookable
                    .Where(x => x.RequiresContractRenewal && !x.isCurrent)
                    .ToList();
                config.TariffsVVL.ForEach(x => x.businessCase = EBusinessCase.vvltw);

                config.RenewContractWithTariffChangePossible = config.TariffsVVLTW.Count > 0;

                config.TariffsTW = bookable
                    .Where(x => x.DoesNotRequiresContractRenewal && !x.isCurrent)
                    // todo: +nils && !x.IsCurrentBaseTariff) - not delivered by api
                    .ToList();
                config.TariffsVVL.ForEach(x => x.businessCase = EBusinessCase.tw);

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
    }

    //public class CustomerCache : ICacheable {
    //    public List<BookableTariff> tariffs { get; set; }

    //    public List<Promotion> promotions { get; set; }

    //    private readonly EasyPrincipal principal;
    //    private readonly ICache cache;
    //    private readonly IBrandApiService brandApiService;

    //    public CustomerCache(
    //        IBrandApiService brandApiService,
    //        ICache cache,
    //        EasyPrincipal principal) {
    //        this.principal = principal;
    //        this.cache = cache;
    //        this.brandApiService = brandApiService;
    //    }

    //    public string Key
    //    {
    //        get
    //        {
    //            return $"{ContainerContext.Current.Configuration.AppKey}:delaer:promotion#{this.principal.VoId}";
    //        }
    //    }

    //    void Refresh()
    //    {
    //        OperationContext context = new OperationContext()
    //        {
    //            principal = this.principal
    //        };

    //        context.model = new Portfolio() { market = Easy.Domain.Common.Enums.EMarket.PUC };
    //        var prodRemotePUC = this.brandApiService.Run<BookableProductsResponse, BookableProducts>(new BookableProductsRequest(context));
    //        var promPUC = this.brandApiService.Run<PromotionsResponse, PromotionList>(new PromotionsRequest(context));

    //        context.model = new Portfolio() { market = Easy.Domain.Common.Enums.EMarket.PUA };
    //        var prodRemotePUA = this.brandApiService.Run<BookableProductsResponse, BookableProducts>(new BookableProductsRequest(context));

    //        this.tariffs = new List<BookableTariff>();

    //        if (prodRemotePUC.ok)
    //            this.tariffs.AddRange(prodRemotePUC.data.tariffs);

    //        if (prodRemotePUA.ok)
    //            this.tariffs.AddRange(prodRemotePUA.data.tariffs);

    //        if (promPUC.ok)
    //            this.promotions = (List<Promotion>)promPUC.data.GetData();

    //        this.cache.SetObjectAsync(this).Wait();
    //    }
    //}
}
