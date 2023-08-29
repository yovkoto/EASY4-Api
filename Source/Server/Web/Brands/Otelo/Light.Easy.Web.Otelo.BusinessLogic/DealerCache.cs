namespace Light.Easy.Web.Otelo.BusinessLogic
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
    using Light.Easy.Web.Otelo.Domain;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Model.Store;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Light.Easy.Web.Otelo.Domain.Utils;
    using Newtonsoft.Json;

    public class DealerCache : ICacheable
    {
        /// <summary>
        /// the user who intialiy created the cache
        /// </summary>
        public string Initiator { get; set; }

        public BrandDTO epmPortfolio { get; set; }

        public List<ProductDTO> tariffs { get; set; }

        public List promotions { get; set; }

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

        private string GetKeyCustomer(string msisdn)
        {
            return $"{ContainerContext.Current.Configuration.AppKey}:dealer:customer#{this.principal.VoId}:{MsisdnHelper.ToGermanMsisdn(msisdn)}";
        }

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

            OperationContext context = new OperationContext()
            {
                Principal = this.principal
            };

            context.Model = new Portfolio() { Market = EMarket.PUC };
            var prodRemotePUC = this.brandApiService.Run<BookableProductsResponse, BookableProducts>(new BookableProductsRequest(context));
            var promPUC = this.brandApiService.Run<PromotionsResponse, List>(new PromotionsRequest(context));

            context.Model = new Portfolio() { Market = EMarket.PUA };
            var prodRemotePUA = this.brandApiService.Run<BookableProductsResponse, BookableProducts>(new BookableProductsRequest(context));

            this.tariffs = new List<ProductDTO>();

            if (prodRemotePUC.Ok)
            {
                this.AddTariffsToBookable(EMarket.PUC, this.tariffs, prodRemotePUC.Data.Tariffs); // this.tariffs.AddRange(prodRemotePUC.data.tariffs.Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)));
            }

            if (prodRemotePUA.Ok)
            {
                this.AddTariffsToBookable(EMarket.PUA, this.tariffs, prodRemotePUA.Data.Tariffs); // this.tariffs.AddRange(prodRemotePUA.data.tariffs.Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)));
            }

            if (promPUC.Ok)
            {
                this.AddPromotionsToTarrifs(promPUC.Data, this.tariffs);

                this.promotions = promPUC.Data;
            }

            this.cache.SetObjectAsync(this, Easy.Domain.Common.Defaults.DefaultCacheLifetime).GetAwaiter().GetResult();
        }

        void AddPromotionsToTarrifs(Light.Easy.Web.Otelo.Domain.Model.List promotions, List<ProductDTO> target)
        {
            foreach (var promo in promotions.Bookable)
            {
                var epmPromo = this.epmPortfolio.Options.Where(x => x.Id == promo.Id.ToString()).FirstOrDefault();

                if (epmPromo == null)
                {
                    continue;
                }

                this.PromoLogicOteloRaw(promo, target, epmPromo, false);
            }

            foreach (var promo in promotions.Inclusive)
            {
                var epmPromo = this.epmPortfolio.Options.Where(x => x.Id == promo.Id.ToString()).FirstOrDefault();

                if (epmPromo == null)
                {
                    continue;
                }

                this.PromoLogicOteloRaw(promo, target, epmPromo, true);
            }
        }

        private void PromoLogicOteloRaw(Promotion promo, List<ProductDTO> target, OptionDTO epmPromo, bool mandatory)
        {
            if (promo.CriteriaTariffIdentifiers == null) // for all then
            {
                target.ForEach(t =>
                {
                    t.Hardware.ForEach(h =>
                    {
                        h.Options.Add(new OptionDTO()
                        {
                            Id = promo.Id.ToString(),
                            Type = EServiceType.promotion,
                            Name = promo.Incentives.Count > 0 ? promo.Incentives[0].Title : promo.Name,
                            Tooltip = new TooltipDTO() { Text = promo.Incentives.Count > 0 ? promo.Incentives[0].Description : string.Empty },
                            ActivationFee = epmPromo.ActivationFee,
                            Mandatory = mandatory,
                            excludes = promo.NotBookableWith.Select(nb => nb?.ToString())
                        });

                    });
                });
            }
            else
            {
                promo.CriteriaTariffIdentifiers.ToList().ForEach(cti =>
                {
                    var targetIndex = target.FindIndex(t => t.Id == cti);
                    if (targetIndex > -1 && target[targetIndex].Hardware != null)
                    {
                        foreach (var hh in target[targetIndex].Hardware)
                        {
                            if (promo.CriteriaHardware == null || promo.CriteriaHardware.Count() == 0)
                            {
                                hh.Options.Add(new OptionDTO()
                                {
                                    Id = promo.Id.ToString(),
                                    Type = EServiceType.option,
                                    Name = promo.Incentives.Count > 0 ? promo.Incentives[0].Title : promo.Name,
                                    Tooltip = new TooltipDTO() { Text = promo.Incentives.Count > 0 ? promo.Incentives[0].Description : string.Empty },
                                    ActivationFee = epmPromo.ActivationFee,
                                    Mandatory = mandatory,
                                    excludes = promo.NotBookableWith.Select(nb => nb?.ToString())
                                });
                            }
                            else
                            {
                                var magmaHW = promo.CriteriaHardware.Where(hc => hc == hh.Id).FirstOrDefault();

                                if (magmaHW != null)
                                {
                                    hh.Options.Add(new OptionDTO()
                                    {
                                        Id = promo.Id.ToString(),
                                        Type = EServiceType.option,
                                        Name = promo.Incentives.Count > 0 ? promo.Incentives[0].Title : promo.Name,
                                        Tooltip = new TooltipDTO() { Text = promo.Incentives.Count > 0 ? promo.Incentives[0].Description : string.Empty },
                                        ActivationFee = epmPromo.ActivationFee,
                                        Mandatory = mandatory,
                                        excludes = promo.NotBookableWith.Select(nb => nb?.ToString())
                                    });
                                }
                            }
                        }
                    }
                });
            }
        }

        private void AddTariffsToBookable(
            EMarket market,
            List<ProductDTO> target,
            IEnumerable<BookableTariff> tariffs)
        {
            // how it used to be
            var data = tariffs.Select(x => MappingProfile.MapperInstance.Map<ProductDTO>(x)).ToList();

            foreach (var d in data)
            {
                d.CreditDebitType = market == EMarket.PUC ? ECreditDebitType.postpaid : ECreditDebitType.prepaid;

                var epm = this.epmPortfolio.Products.FirstOrDefault(y => y.Id == d.Id);
            }

            target.AddRange(data);

            return;

            // saga portfolio otelo new logic

            foreach (var tariff in tariffs.ToList())
            {
                var epm = this.epmPortfolio.Products.FirstOrDefault(p => p.Id == tariff.Id.ToString());

                if (epm == null )
                {
                    continue;
                }


                var product = epm;
               
                product.CreditDebitType = market == EMarket.PUC ? ECreditDebitType.postpaid : ECreditDebitType.prepaid;
                product.BusinessCases = epm.BusinessCases;

                if(tariff.Id == 6)
                {
                    var test = 1;
                }

                // create simonly records
                if (tariff.Hardware == null || tariff.Hardware.Count() == 0)
                {
                    if (tariff.Options == null)
                    {
                        continue;
                    }
                    else
                    {
                        foreach (var option in tariff.Options)
                        {
                            var simOnlyHardware = product.Hardware == null ? null : product.Hardware.FirstOrDefault(h => h.Id == HardwareClasses.SIMONLY);

                            if (simOnlyHardware == null)
                            {
                                HardwareDTO simOnlyHardwareDTO = new HardwareDTO()
                                {
                                    Id = HardwareClasses.SIMONLY,
                                    MonthlyFee = new FeeDTO() { Price = 0, Type = EFeeType.activation, Unit = "€" },
                                    Options = new List<OptionDTO>()
                                };

                                var portfolioOption = this.epmPortfolio.Options.FirstOrDefault(po => po.Id == option.Id);

                                if (portfolioOption == null)
                                {
                                    OptionDTO optionDTO = this.CreateOptionDTO(option);
                                    simOnlyHardwareDTO.Options.Add(optionDTO);
                                }
                                else
                                {
                                    simOnlyHardwareDTO.Options.Add(portfolioOption);
                                }

                                if(product.Hardware == null)
                                {
                                    product.Hardware = new List<HardwareDTO>();
                                }

                                product.Hardware.Add(simOnlyHardwareDTO);
                            }
                            else
                            {
                                var optionIndex = simOnlyHardware.Options.FindIndex(opt => opt.Id == option.Id);
                                if (optionIndex > -1)
                                {
                                    var hardwareIndex = product.Hardware.FindIndex(h => h.Id == HardwareClasses.SIMONLY);
                                    product.Hardware[hardwareIndex].Options[optionIndex] = this.CreateOptionDTO(option);
                                }
                                else
                                {
                                    var hardwareIndex = product.Hardware.FindIndex(h => h.Id == HardwareClasses.SIMONLY);
                                    product.Hardware[hardwareIndex].Options.Add(this.CreateOptionDTO(option));
                                }
                            }
                        }
                    }
                }
                else
                {
                    foreach (var hardware in tariff.Hardware)
                    {
                        var hardwareEPM = product.Hardware == null ? null : product.Hardware.FirstOrDefault(h => h.Id == hardware.HardwareClass);

                        if (hardwareEPM == null)
                        {
                            HardwareDTO hardwareDTO = new HardwareDTO()
                            {
                                Id = hardware.HardwareClass,
                                MonthlyFee = new FeeDTO() { Price = hardware.MonthlyFee, Type = EFeeType.activation, Unit = "€" },
                                Options = new List<OptionDTO>()
                            };

                            if (tariff.Options != null)
                            {
                                foreach (var opt in tariff.Options)
                                {
                                    var portfolioOption = this.epmPortfolio.Options.FirstOrDefault(po => po.Id == opt.Id);

                                    if (portfolioOption == null)
                                    {
                                        OptionDTO optionDTO = this.CreateOptionDTO(opt);
                                        hardwareDTO.Options.Add(optionDTO);
                                    }
                                    else
                                    {
                                        hardwareDTO.Options.Add(portfolioOption);
                                    }
                                }

                                if (product.Hardware == null)
                                {
                                    product.Hardware = new List<HardwareDTO>();
                                }

                                product.Hardware.Add(hardwareDTO);
                            }
                        }
                        else
                        {
                            foreach (var option in tariff.Options)
                            {
                                var optionIndex = hardwareEPM.Options.FindIndex(ser => ser.Id == option.Id);
                                if (optionIndex > -1)
                                {
                                    hardwareEPM.Options[optionIndex] = this.CreateOptionDTO(option);
                                }
                                else
                                {
                                    var hardwareIndex = product.Hardware.FindIndex(h => h.Id == hardware.HardwareClass);
                                    product.Hardware[hardwareIndex].Options.Add(this.CreateOptionDTO(option));
                                }
                            }
                        }
                    }
                }

                target.Add(product);
            }  
        }

        private OptionDTO CreateOptionDTO(TariffOption option)
        {
            return new OptionDTO()
            {
                Id = option.Id,
                Type = EServiceType.option,
                Name = option.Name,
                Tooltip = new TooltipDTO() { Text = option.Tooltip },
                MonthlyFee = new FeeDTO() { Price = (int)option.Price, Type = EFeeType.activation, Unit = "€" },
                excludes = option.Excludes
            };
        }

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

        void PrepareNewCustomerProducts(
            BrandDTO brand,
            List<ProductDTO> tariffs)
        {
            foreach (var t in tariffs)
            {
                var epm = this.epmPortfolio.Products.Where(x => x.Id == t.Id).FirstOrDefault();

                if (epm != null)
                {
                    var hardware = t.Hardware;

                    if (hardware == null)
                    {
                        hardware = new List<HardwareDTO>();
                    }

                    // otelo postpaid BNT is allways with SIM, but its not being delivered so add it
                    if (epm.CreditDebitType == ECreditDebitType.postpaid
                        && epm.BusinessCases == EBusinessCase.bnt
                        && epm.Hardware.Select(x => x.Id == HardwareClasses.SIMONLY) == null)
                    {
                        hardware.Add(new HardwareDTO()
                        {
                            Id = HardwareClasses.SIMONLY
                        });
                    }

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
                        {
                            prod.ActivationType |= EActivationType.portDefault;
                        }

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
                            {
                                prod.ActivationType |= EActivationType.portDefault;
                            }

                            brand.Products.Add(prod);
                        }
                        else
                        {
                            prod.Hardware.Add(h);
                        }

                        // not given for booking of any kind in epm so
                        if (epm.BusinessCases == EBusinessCase.undefined)
                        {
                            prod.Bookable = false;
                        }
                        else
                        {
                            // add optios for this prod-hw
                            prod.Options = t.Options;
                        }

                        brand.BookableProducts.Add(prod);
                    }
                }
            }
        }

        /// <summary>
        /// Herewith we determine which products for which businesscaeses are possible
        /// </summary>
        /// <param name="contract"></param>
        /// <returns></returns>
        ContractConfiguration GetConfiguration(ContractDTO contract)
        {
            var bookable = contract.BookableProducts.Select(x => MappingProfile.MapperInstance.Map<BookableTariff>(x)).ToList();
            var booked = MappingProfile.MapperInstance.Map<BookedTariff>(contract.BookedProduct);

            ContractConfiguration config = new ContractConfiguration()
            {
                // compatibility so set VVLTarif to current Tariff
                TargetVvlTariff = contract.BookedProduct.Id
            };

            config.TariffsVVL = new List<BookableTariff>();
            config.TariffsTW = new List<BookableTariff>();
            config.TariffsVVLTW = new List<BookableTariff>();

            if (bookable != null && bookable.Count() > 0)
            {
                foreach (var b in bookable)
                {
                    bool isCurrent = b.IsCurrent; // booked.Id == b.Id;

                    var cVVLwithHw = b.GetConditionFor(EBusinessCase.vvl, true);
                    var cVVLnoHw = b.GetConditionFor(EBusinessCase.vvl, false);
                    var cTWwithHw = b.GetConditionFor(EBusinessCase.tw, true);
                    var cTWnoHw = b.GetConditionFor(EBusinessCase.tw, false);

                    if (cVVLwithHw != null || cVVLnoHw != null)
                    {
                        var bb = JsonConvert.DeserializeObject<BookableTariff>(JsonConvert.SerializeObject(b));

                        if (cVVLwithHw == null)
                        {
                            bb.Hardware = new List<Hardware>();
                        }

                        if (cVVLnoHw != null)
                        {
                            bb.SetSimOnly();
                        }

                        if (isCurrent)
                        {
                            config.TariffsVVL.Add(bb);
                        }
                        else
                        {
                            config.TariffsVVLTW.Add(bb);
                        }
                    }

                    if (!isCurrent && cTWwithHw != null || cTWnoHw != null)
                    {
                        var bb = JsonConvert.DeserializeObject<BookableTariff>(JsonConvert.SerializeObject(b));

                        if (cTWwithHw == null)
                        {
                            bb.Hardware = new List<Hardware>();
                        }

                        if (cTWnoHw != null)
                        {
                            bb.SetSimOnly();
                        }

                        if (bb.DoesNotRequiresContractRenewal)
                        {
                            config.TariffsTW.Add(bb);
                        }
                        else
                        {
                            if (!config.TariffsVVLTW.Select(x => x.Id).ToList().Contains(bb.Id))
                            {
                                config.TariffsVVLTW.Add(bb);
                            }
                        }
                    }
                }

                if (config.TariffsVVL.Count > 0)
                {
                    config.RenewContractPossible = true;
                }

                if (config.TariffsVVLTW.Count > 0 || config.TariffsTW.Count > 0)
                {
                    config.TariffChangePossible = true;
                }

                config.TariffsVVLTW.ForEach(x => x.BusinessCase = EBusinessCase.vvltw);
                config.TariffsVVL.ForEach(x => x.BusinessCase = EBusinessCase.vvl);
                config.TariffsTW.ForEach(x => x.BusinessCase = EBusinessCase.tw);

                /*
                config.TariffsVVL = bookable
                    .Where(x => x.RequiresContractRenewal && x.IsCurrent)
                    .ToList();

                config.TariffsVVL.ForEach(x => x.BusinessCase = EBusinessCase.vvl);

                config.RenewContractPossible = config.TariffsVVL.Count > 0;

                config.TariffsVVLTW = bookable
                    .Where(x => x.RequiresContractRenewal && !x.IsCurrent)
                    .ToList();
                config.TariffsVVLTW.ForEach(x => x.BusinessCase = EBusinessCase.vvltw);

                config.RenewContractWithTariffChangePossible = config.TariffsVVLTW.Count > 0;

                config.TariffsTW = bookable
                    .Where(x => x.DoesNotRequiresContractRenewal && !x.IsCurrent)
                    .ToList();
                config.TariffsTW.ForEach(x => x.BusinessCase = EBusinessCase.tw);

                config.TariffChangePossible = config.TariffsTW.Count > 0;
                */
            }

            if (!booked.TariffChangePossible)
            {
                config.TariffChangePossible = config.RenewContractWithTariffChangePossible = false;
            }

            if (booked.ChangeTariffFlag || booked.RenewContractFlag)
            {
                config.RemoveSubPossible = config.RenewContractPossible = config.TariffChangePossible = config.RenewContractWithTariffChangePossible = false;
            }

            return config;
        }

        public async Task RemoveCustomer(string msisdn)
        {
            await this.cache.GetAndRemoveObjectAsync<ContractDTO>(this.GetKeyCustomer(msisdn));
        }

        public async Task<ContractDTO> GetPortfolioForCustomer(
            ContractDTO contract,
            List<Promotion> promotions)
        {
            ContractDTO c = await this.cache.GetObjectAsync<ContractDTO>(this.GetKeyCustomer(contract.Msisdn));

            if (c != null)
            {
                contract = c;
                return contract;
            }

            var cfg = this.GetConfiguration(contract);

            List<ProductDTO> products = new List<ProductDTO>();

            if (cfg.TariffChangePossible || cfg.RenewContractPossible)
            {
                // create a mapping prod-hw with the options linked for each buinesscase
                foreach (var t in cfg.TariffsAll)
                {
                    foreach (var h in t.Hardware)
                    {
                        ProductDTO p = new ProductDTO()
                        {
                            Id = t.Id.ToString(),
                            BusinessCases = t.BusinessCase,
                            CreditDebitType = ECreditDebitType.postpaid,
                            ActivationType = EActivationType.updateContract,
                            Hardware = new List<HardwareDTO>()
                            {
                                new HardwareDTO()
                                {
                                    Id = h.HardwareClass
                                }
                            },
                            Options = t.Options.Select(y => MappingProfile.MapperInstance.Map<OptionDTO>(y)).ToList()
                        };

                        products.Add(p);
                    }
                }
            }

            // override them for
            contract.BookableProducts = products;

            if (contract.BookableProducts.Count > 0)
            {
                this.AddPromotionsToBookable(contract.BookableProducts, promotions);
            }

#if DEBUG
            promotions.Add(new Promotion() { Id = 21620 });
#endif

            // 2023-07-21 sm - promotions as services bookable
            if (promotions != null)
            {
                foreach (var p in promotions)
                {
                    var epm = this.epmPortfolio.Options.Where(x => x.Id == p.Id.ToString()).FirstOrDefault();

                    if (epm != null && epm.Type.HasFlag(EServiceType.promotionAsOption))
                    {
                        contract.BookableOptions.Add(epm);
                    }
                }
            }

            await this.cache.SetObjectAsync(this.GetKeyCustomer(contract.Msisdn), contract, Easy.Domain.Common.Defaults.DefaultCacheLifetime);

            return contract;
        }

        void AddPromotionsToBookable(
            List<ProductDTO> bookableProducts,
            List<Promotion> promotions)
        {
            if (promotions == null)
            {
                return;
            }

            foreach (var p in promotions)
            {
                var pepm = this.epmPortfolio.Options
                    .Where(x => x.Type == Easy.Domain.Common.Enums.EServiceType.promotion && x.Id == p.Id.ToString()).FirstOrDefault();

                /*
                if (pepm == null)
                {
                    Log.Logger.Warning($"Promotion {p.id} not in epm");
                    continue;
                }
                */
                System.Diagnostics.Trace.WriteLine("promo" + p.Id);

                // if null then for all
                var criteriaTariffs = p.CriteriaTariffIdentifiers ?? bookableProducts.Select(x => x.Id).ToList();

                foreach (var c in criteriaTariffs)
                {
                    // if null then for all
                    var criteriaHardware = p.CriteriaHardware == null || p.CriteriaHardware.Count() == 0 ?
                        HardwareClasses.items.Select(x => x.Id).ToList() : p.CriteriaHardware;

                    foreach (var h in criteriaHardware)
                    {
                        string hardwareId = h;

                        // todo: remove later --- tempfix
                        if (hardwareId.StartsWith("*"))
                        {
                            hardwareId = "HW-I-V-" + h.Replace("*", string.Empty) + "-1";
                        }

                        // find the product+hw from the bookable list
                        var pbra = bookableProducts.Where(x => x.Id == c
                            && x.Hardware != null
                            && x.Hardware.Count > 0
                            && x.Hardware[0].Id == hardwareId
                            && x.BusinessCases == p.BusinessCaseFromContext).FirstOrDefault();

                        if (pbra == null)
                        {
                            // Log.Logger.Warning($"Promotion {p.id} bookable for product not delivered {c}"); // TODO IMPLEMENT AS DEPENDANCY INJECTION AND ACCEPT ILooger interface
                            continue;
                        }

                        pbra.Options.Add(MappingProfile.MapperInstance.Map<OptionDTO>(p));
                    }
                }
            }
        }
    }

    public class CustomerCache : ICacheable
    {
        private readonly string key;

        public CustomerCache(string key)
        {
            this.key = key;
        }

        public string Key
        {
            get { return this.key; }
        }
    }
}
