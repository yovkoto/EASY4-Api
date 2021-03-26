<<<<<<< HEAD
﻿using Light.Easy.Booking.Domain;
using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Services.Mapping;
using Light.Easy.Domain.Shared.Models;
using Light.Easy.Models.DTO.Booking;
using Light.Easy.Web.Otelo.Domain;
using Light.Easy.Web.Otelo.Domain.Enums;
using Light.Easy.Web.Otelo.Domain.Model;
using Light.Easy.Web.Otelo.Domain.Model.Store;
using Light.Easy.Web.Otelo.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using Light.Easy.Domain.Common.Utils;
=======
﻿

>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6

namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain;
    using Light.Easy.Web.Otelo.Domain.Enums;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Store;
    using Light.Easy.Web.Otelo.Domain.Utils;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// This class will prepare produts, options etc for booking in the UI
    /// </summary>
<<<<<<< HEAD
    //public class ProductMapper
    //{
    //    /// <summary>
    //    /// Will add the appropriate activities(vvl, tw) to the customer contract
    //    /// </summary>
    //    /// <param name="process"></param>
    //    /// <param name="pc"></param>
    //    public void PrepareProcessExistingCustomer(ProcessDTO process,
    //        DealerCache pc) {

    //        var cfg = this.GetConfiguration(process);

    //        if (cfg.RenewContractPossible)
    //        {
    //            cfg.RenewContractPossible = false;
    //        }

    //        if (cfg.RenewContractPossible)
    //        {
    //            PrepareProductExistingCustomer(EBusinessCase.vvl,
    //                cfg.TariffsVVL,
    //                process.customer.contracts[0],
    //                pc);
    //        }

    //        if (cfg.TariffChangePossible)
    //        {
    //            PrepareProductExistingCustomer(EBusinessCase.tw,
    //                cfg.TariffsTW,
    //                process.customer.contracts[0],
    //                pc);
    //        }

    //        if (cfg.RenewContractWithTariffChangePossible)
    //        {
    //            PrepareProductExistingCustomer(EBusinessCase.vvltw,
    //                cfg.TariffsVVLTW,
    //                process.customer.contracts[0],
    //                pc);
    //        }
    //    }

    //    ContractConfiguration GetConfiguration(ProcessDTO process)
    //    {
    //        var contract = process.customer.contracts[0];
    //        var bookable = contract.bookableProducts.Select(x => MappingProfile.MapperInstance.Map<BookableTariff>(x)).ToList();
    //        var booked = MappingProfile.MapperInstance.Map<BookedTariff>(contract.bookedProduct);

    //        ContractConfiguration config = new ContractConfiguration()
    //        {
    //            //compatibility so set VVLTarif to current Tariff
    //            targetVvlTariff = contract.bookedProduct.id 
    //        };

    //        if (bookable != null && bookable.Count() > 0)
    //        {
    //            config.TariffsSR = bookable
    //                .Where(x => x.RequiresContractRenewal && x.isCurrent && !x.IncludesHardware)
    //                .ToList();

    //            config.RemoveSubPossible = config.TariffsSR.Count > 0;

    //            config.TariffsVVL = bookable
    //                .Where(x => x.RequiresContractRenewal && x.isCurrent)
    //                .ToList();

    //            config.RenewContractPossible = config.TariffsVVL.Count > 0;

    //            config.TariffsVVLTW = bookable
    //                .Where(x => x.RequiresContractRenewal && !x.isCurrent)
    //                .ToList();

    //            config.RenewContractWithTariffChangePossible = config.TariffsVVLTW.Count > 0;

    //            config.TariffsTW = bookable
    //                .Where(x => x.DoesNotRequiresContractRenewal && !x.isCurrent) 
    //                // todo: +nils && !x.IsCurrentBaseTariff) - not delivered by api
    //                .ToList();

    //            config.TariffChangePossible = config.TariffsTW.Count > 0;
    //        }

    //        if (!booked.tariffChangePossible)
    //        {
    //            config.TariffChangePossible = config.RenewContractWithTariffChangePossible = false;
    //        }

    //        if (booked.changeTariffFlag)
    //        {
    //            config.RemoveSubPossible = config.RenewContractPossible = config.TariffChangePossible = config.RenewContractWithTariffChangePossible = false;
    //        }

    //        return config;
    //    }

    //    /// <summary>
    //    /// Will convert the MW responses from Bookable Tarifs and Options 
    //    /// to Easy3 bookable format VVL/TW
    //    /// </summary>
    //    /// <param name="bc"></param>
    //    /// <param name="products"></param>
    //    /// <param name="contract"></param>
    //    /// <param name="options"></param>
    //    void PrepareProductExistingCustomer(EBusinessCase bc,
    //        List<BookableTariff> products,
    //        ContractDTO contract,
    //        DealerCache portfolio)
    //    {
    //        var a = new CustomerActivityDTO()
    //        {
    //            type = ECustomerActionType.STD,
    //            bc = bc,
    //            active = true,
    //            possibleFrom = DateTime.Now,
    //            purchase = ECustomerActionPurchase.gruen,
    //            name = bc.ToString(), // == EBusinessCase.vvl ? Resources.OrderManager.VVL : bc == EBusinessCase.vvltw ? Resources.OrderManager.VVLwithTW : Resources.OrderManager.TW,
    //            products = new List<ProductDTO>()
    //        };

    //        foreach (var t in products)
    //        {
    //            var apiTariff = portfolio.apiPortfolio.products.Where(x => x.id == t.id.ToString()).FirstOrDefault();

    //            var p = new ProductDTO()
    //            {
    //                id = t.id.ToString(),
    //                businessCases = bc,
    //                hashw = t.HasHardware(bc),
    //                creditDebitType = ECreditDebitType.postpaid,
    //                hardware = new List<HardwareDTO>() { new HardwareDTO() { id = HardwareClasses.SIMONLY } }
    //            };

    //            if (p.hashw)
    //            {
    //                p.hardware = portfolio.epmPortfolio.hardware.Where(x => x.id != HardwareClasses.SIMONLY).Select(x => new HardwareDTO()
    //                {
    //                    id = x.id,
    //                    businessCase = bc
    //                }).ToList();
    //            }

    //            List<TariffOption> lopt = apiTariff == null || apiTariff.options == null ? new List<TariffOption>()
    //                : apiTariff.options.ToList();

    //            //2020.08.05 sm DONT REMOVE IS FIX but ITS WRONG, shoulb check account
    //            var opt = lopt.Select(x => x.id).ToList();

    //            foreach (var s in p.hardware)
    //            {
    //                s.options = portfolio.epmPortfolio.options.Where(x => opt.Contains(x.id)).Select(x => new OptionDTO()
    //                {
    //                    id = x.id,
    //                    mandatory = false,
    //                    activationFee = x.activationFee,
    //                    monthlyFee = x.monthlyFee
    //                }).ToList();
    //            }

    //            a.products.Add(p);
    //        }

    //        contract.actions.Add(a);
    //    }

    //    public object PrepareBrand(
    //        DealerCache portfolio)
    //    {
    //        try
    //        {
    //            //create a new brand which will be filled with posible products, hardware etc
    //            var br = new BrandDTO()
    //            {
    //                id = portfolio.epmPortfolio.id,
    //                products = new List<ProductDTO>(),
    //                options = portfolio.epmPortfolio.options,
    //                hardware = portfolio.epmPortfolio.hardware
    //            };

    //            //we iterate through the portfolio delivered from EPM
    //            foreach (var brandProduct in portfolio.epmPortfolio.products)
    //            {
    //                var currentProduct = new ProductDTO()
    //                {
    //                    id = brandProduct.id,
    //                    name = brandProduct.name
    //                };

    //                //store the BC and reset it
    //                var businessCasesForProduct = brandProduct.businessCases;

    //                brandProduct.hardware = new List<HardwareDTO>();

    //                //the old Global
    //                var remoteProduct = portfolio.apiPortfolio.Where(x => x.id == int.Parse(brandProduct.id)).FirstOrDefault();

    //                //not configured in epm for anything
    //                if (businessCasesForProduct == EBusinessCase.undefined)
    //                {
    //                    brandProduct.bookable = false;
    //                }

    //                //local product not found in middleware so disable it
    //                if (remoteProduct == null)
    //                {
    //                    currentProduct.bookable = false;
    //                }

    //                //if mnp true both cases are available
    //                if (remoteProduct.CanMnp)
    //                {
    //                    brandProduct.activationType |= EActivationType.portDefault;
    //                }

    //                //MW delivers only bookable products
    //                brandProduct.businessCases |= EBusinessCase.bnt;

    //                /*
    //                if (remoteProduct.Avaialbility.HasFlag(EAvailability.account))
    //                {
    //                    brandProduct.businessCases.Add(EBusinessCase.tw);
    //                    brandProduct.businessCases.Add(EBusinessCase.vvl);
    //                    brandProduct.businessCases.Add(EBusinessCase.vvltw);
    //                }
    //                */

    //                if (remoteProduct.options != null)
    //                {
    //                    foreach (var s in remoteProduct.options)
    //                    {
    //                        var svc = br.options.Where(x => x.id == s.id).FirstOrDefault();

    //                        if (svc == null)
    //                        {
    //                            svc = new OptionDTO()
    //                            {
    //                                id = s.id,
    //                                type = EServiceType.option,
    //                                name = s.name,
    //                                monthlyFee = new FeeDTO(s.price)
    //                            };

    //                            br.options.Add(svc);
    //                        }

    //                        if (svc.type != EServiceType.option)
    //                        {
    //                            continue;
    //                        }

    //                        /*
    //                        CheckAddService(portfolio, currentProduct, new OptionDTO()
    //                        {
    //                            id = s.id,
    //                            mandatory = false,
    //                            businessCase = EBusinessCase.bnt
    //                        }, remoteProduct, false);
    //                        */

    //                        var jsvc = br.options.Where(x => x.id == s.id).FirstOrDefault();

    //                        if (jsvc != null)
    //                            jsvc.excludes = s.excludes;
    //                    }

    //                    if (brandProduct.creditDebitType == ECreditDebitType.prepaid)
    //                    {
    //                        brandProduct.options = remoteProduct.options.Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x)).ToList();
    //                    }
    //                }
    //                else
    //                {
    //                    /*
    //                    CheckAddService(portfolio,
    //                        currentProduct, 
    //                        new OptionDTO() { businessCase = EBusinessCase.bnt },
    //                        remoteProduct, 
    //                        true);
    //                    */
    //                }

    //                //2019-10-21 sm some dealers do not get any promotions so dictionary is empty
    //                List<Domain.Model.Promotion> proms = promotions.items?.ToList() ?? new List<Domain.Model.Promotion>();

    //                if (proms.Count > 0)
    //                {
    //                    foreach (var prom in proms)
    //                    {
    //                        var svcGlob = br.options.Where(x => x.id == prom.id.ToString()).FirstOrDefault();

    //                        //not assignable to this tariff
    //                        if (prom.criteriaTariffIdentifiers == null || !prom.criteriaTariffIdentifiers.Contains(currentProduct.id))
    //                        {
    //                            continue;
    //                        }

    //                        //not found locally
    //                        if (svcGlob == null)
    //                        {
    //                            continue;
    //                        }

    //                        if (prom.context.HasFlag(EPromotionContext.registerMember))
    //                            svcGlob.businessCase |= EBusinessCase.bnt;
    //                        if (prom.context.HasFlag(EPromotionContext.renewContract))
    //                            svcGlob.businessCase |= EBusinessCase.vvl;
    //                        if (prom.context.HasFlag(EPromotionContext.renewContractAndChangeTarif))
    //                            svcGlob.businessCase |= EBusinessCase.vvltw;
    //                        if (prom.context.HasFlag(EPromotionContext.changeTarif))
    //                            svcGlob.businessCase |= EBusinessCase.tw;

    //                        /*
    //                        CheckAddService(portfolio, currentProduct, new OptionDTO()
    //                        {
    //                            id = prom.id.ToString(),
    //                            mandatory = prom.type == EPromotionType.inclusive,
    //                            businessCase = svcGlob.businessCase,
    //                            activationFee = svcGlob.activationFee
    //                        }, remoteProduct, false);
    //                        */

    //                        //svcGlob.tooltip = prom.GetTooltipp();
    //                        svcGlob.mandatory = prom.type == EPromotionType.inclusive;
    //                    }
    //                }

    //                br.products.Add(brandProduct);
    //            }

    //            return br;
    //        }
    //        catch (Exception e)
    //        {
    //            throw new Exception("Prepare brand otelo failed", e);
    //        }
    //    }

    //    void CheckAddService(
    //        DealerCache pc,
    //        BrandDTO brandOutput,
    //        ProductDTO currentProduct,
    //        OptionDTO service,
    //        Otelo.Domain.Model.Store.Product remoteProduct,
    //        bool addWithoutServices)
    //    {
    //        // if the product has no services at all
    //        if (!addWithoutServices)
    //        {
    //            var brandService = pc.epmPortfolio.options.Where(x => x.id == service.id).FirstOrDefault();

    //            if (brandService == null)
    //            {
    //                brandOutput.options.Add(service);
    //            }
    //        }

    //        var sim = HardwareClasses.items.Where(x => x.id == HardwareClasses.SIMONLY).First();

    //        foreach (var bc in currentProduct.businessCases.ToList<EBusinessCase>())
    //        {
    //            if (!service.businessCase.HasFlag(bc))
    //                continue;

    //            // in the first iteration the hardware is empty so fill it
    //            if (currentProduct.hardware == null)
    //            {
    //                currentProduct.hardware = HardwareClasses.items.Select(x => x.ToDTO()).ToList();
    //            }

    //            //simonly added to all BNT tariffs
    //            if (bc == EBusinessCase.bnt && !currentProduct.hardware.Select(x => x.id).Contains(HardwareClasses.SIMONLY))
    //            {
    //                currentProduct.hardware.Add(sim.ToDTO());
    //            }

    //            foreach (var s in currentProduct.hardware)
    //            {
    //                var sub = currentProduct.hardware
    //                    .Join(HardwareClasses.items, ss => ss.id, d => d.id, (ss, d) => new { SS = ss, D = d })
    //                    .Where(x => x.D.id == s.id && x.SS.businessCase == bc)
    //                    .Select(x => x.SS)
    //                    .FirstOrDefault();

    //                //for WLAN box 
    //                if (addWithoutServices && s.id == sim.id)
    //                    continue;

    //                if (sub == null)
    //                {
    //                    sub = new HardwareDTO()
    //                    {
    //                        businessCase = bc,
    //                        id = HardwareClasses.items.Where(x => x.id == s.id).FirstOrDefault().id,
    //                        options = new List<OptionDTO>()
    //                    };

    //                    currentProduct.hardware.Add(sub);
    //                }

    //                if (sub.options == null)
    //                    sub.options = new List<OptionDTO>();

    //                sub.options.Add(new OptionDTO()
    //                {
    //                    id = service.id,
    //                    mandatory = service.mandatory 
    //                });
    //            }
    //        }
    //    }
    //}
=======
    public class ProductMapper
    {
        /// <summary>
        /// Will add the appropriate activities(vvl, tw) to the customer contract
        /// </summary>
        /// <param name="process"></param>
        /// <param name="pc"></param>
        public void PrepareProcessExistingCustomer(ProcessDTO process,
            PortfolioCache pc)
        {

            var cfg = this.GetConfiguration(process);

            if (cfg.RenewContractPossible)
            {
                cfg.RenewContractPossible = false;
            }

            if (cfg.RenewContractPossible)
            {
                PrepareProductExistingCustomer(EBusinessCase.vvl,
                    cfg.TariffsVVL,
                    process.customer.contracts[0],
                    pc);
            }

            if (cfg.TariffChangePossible)
            {
                PrepareProductExistingCustomer(EBusinessCase.tw,
                    cfg.TariffsTW,
                    process.customer.contracts[0],
                    pc);
            }

            if (cfg.RenewContractWithTariffChangePossible)
            {
                PrepareProductExistingCustomer(EBusinessCase.vvltw,
                    cfg.TariffsVVLTW,
                    process.customer.contracts[0],
                    pc);
            }
        }

        ContractConfiguration GetConfiguration(ProcessDTO process)
        {
            var contract = process.customer.contracts[0];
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

                config.RenewContractPossible = config.TariffsVVL.Count > 0;

                config.TariffsVVLTW = bookable
                    .Where(x => x.RequiresContractRenewal && !x.isCurrent)
                    .ToList();

                config.RenewContractWithTariffChangePossible = config.TariffsVVLTW.Count > 0;

                config.TariffsTW = bookable
                    .Where(x => x.DoesNotRequiresContractRenewal && !x.isCurrent)
                    // todo: +nils && !x.IsCurrentBaseTariff) - not delivered by api
                    .ToList();

                config.TariffChangePossible = config.TariffsTW.Count > 0;
            }

            if (booked.changeTariffFlag)
            {
                config.TariffChangePossible = config.RenewContractWithTariffChangePossible = false;
            }

            if (booked.changeTariffFlag)
            {
                config.RemoveSubPossible = config.RenewContractPossible = config.TariffChangePossible = config.RenewContractWithTariffChangePossible = false;
            }

            return config;
        }

        /// <summary>
        /// Will convert the MW responses from Bookable Tarifs and Options 
        /// to Easy3 bookable format VVL/TW
        /// </summary>
        /// <param name="bc"></param>
        /// <param name="products"></param>
        /// <param name="contract"></param>
        /// <param name="options"></param>
        void PrepareProductExistingCustomer(EBusinessCase bc,
            List<BookableTariff> products,
            ContractDTO contract,
            PortfolioCache portfolio)
        {
            var a = new CustomerActivityDTO()
            {
                type = ECustomerActionType.STD,
                bc = bc,
                active = true,
                possibleFrom = DateTime.Now,
                purchase = ECustomerActionPurchase.gruen,
                name = bc.ToString(), // == EBusinessCase.vvl ? Resources.OrderManager.VVL : bc == EBusinessCase.vvltw ? Resources.OrderManager.VVLwithTW : Resources.OrderManager.TW,
                products = new List<CustomerActionProduct>()
            };

            foreach (var t in products)
            {
                var apiTariff = portfolio.apiProducts.Where(x => x.id == t.tariffIdentifier).FirstOrDefault();

                var p = new CustomerActionProduct()
                {
                    id = t.tariffIdentifier.ToString(),
                    bc = bc,
                    hashw = t.HasHardware(bc),
                    creditDebitType = ECreditDebitType.postpaid,
                    subs = new List<ActivationProductSubJson>() { new ActivationProductSubJson() { id = HardwareClasses.SIMONLY } }
                };

                if (p.hashw)
                {
                    p.subs = portfolio.brand.hardware.Where(x => x.id != HardwareClasses.SIMONLY).Select(x => new ActivationProductSubJson()
                    {
                        id = x.id,
                        businessCase = bc
                    }).ToList();
                }

                List<TariffOption> lopt = apiTariff == null || apiTariff.options == null ? new List<TariffOption>()
                    : apiTariff.options.ToList();

                //2020.08.05 sm DONT REMOVE IS FIX but ITS WRONG, shoulb check account
                //var opt = lopt.Where(x => x.AvailableFor.HasFlag(EAvailability.account)).Select(x => x.tariffoption_id).ToList();
                var opt = lopt.Select(x => x.id).ToList();

                foreach (var s in p.subs)
                {
                    s.services = portfolio.brand.options.Where(x => opt.Contains(x.id)).Select(x => new ActivationProductSubServiceJson()
                    {
                        service_id = x.id,
                        mandatory = 0,
                        fee = x.activationFee ?? x.monthlyFee
                    }).ToList();
                }

                a.products.Add(p);
            }

            contract.actions.Add(a);
        }

        public object PrepareBrand(
            PortfolioCache portfolio,
            PromotionCache promotions)
        {
            try
            {
                //create a new brand which will be filled with posible products, hardware etc
                var br = new BrandDTO()
                {
                    id = portfolio.brand.id,
                    products = new List<ProductDTO>(),
                    options = portfolio.brand.options,
                    hardware = portfolio.brand.hardware
                };

                //we iterate through the portfolio delivered from EPM
                foreach (var brandProduct in portfolio.brand.products)
                {
                    var currentProduct = new ProductDTO()
                    {
                        id = brandProduct.id,
                        name = brandProduct.name
                    };

                    //store the BC and reset it
                    var businessCasesForProduct = brandProduct.businessCases;

                    brandProduct.hardware = new List<HardwareDTO>();

                    //the old Global
                    var remoteProduct = portfolio.apiProducts.Where(x => x.id == int.Parse(brandProduct.id)).FirstOrDefault();

                    //not configured in epm for anything
                    if (businessCasesForProduct.Count == 0)
                    {
                        brandProduct.bookable = false;
                    }

                    //local product not found in middleware so disable it
                    if (remoteProduct == null)
                    {
                        currentProduct.bookable = false;
                    }

                    //if mnp true both cases are available
                    if (remoteProduct.CanMnp)
                    {
                        brandProduct.activationType |= EActivationType.portDefault;
                    }

                    //MW delivers only bookable products
                    brandProduct.businessCases.Add(EBusinessCase.bnt);

                    /*
                    if (remoteProduct.Avaialbility.HasFlag(EAvailability.account))
                    {
                        brandProduct.businessCases.Add(EBusinessCase.tw);
                        brandProduct.businessCases.Add(EBusinessCase.vvl);
                        brandProduct.businessCases.Add(EBusinessCase.vvltw);
                    }
                    */

                    if (remoteProduct.options != null)
                    {
                        foreach (var s in remoteProduct.options)
                        {
                            var svc = br.options.Where(x => x.id == s.id).FirstOrDefault();

                            if (svc == null)
                            {
                                svc = new OptionDTO()
                                {
                                    id = s.id,
                                    type = EServiceType.option,
                                    name = s.name,
                                    monthlyFee = new FeeDTO(s.price)
                                };

                                br.options.Add(svc);
                            }

                            if (svc.type != EServiceType.option)
                            {
                                continue;
                            }

                            /*
                            CheckAddService(portfolio, currentProduct, new OptionDTO()
                            {
                                id = s.id,
                                mandatory = false,
                                businessCase = EBusinessCase.bnt
                            }, remoteProduct, false);
                            */

                            var jsvc = br.options.Where(x => x.id == s.id).FirstOrDefault();

                            if (jsvc != null)
                                jsvc.excludes = s.excludes;
                        }

                        if (brandProduct.creditDebitType == ECreditDebitType.prepaid)
                        {
                            brandProduct.options = remoteProduct.options.Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x)).ToList();
                        }
                    }
                    else
                    {
                        /*
                        CheckAddService(portfolio,
                            currentProduct, 
                            new OptionDTO() { businessCase = EBusinessCase.bnt },
                            remoteProduct, 
                            true);
                        */
                    }

                    //2019-10-21 sm some dealers do not get any promotions so dictionary is empty
                    List<Domain.Model.Promotion> proms = promotions.items?.ToList() ?? new List<Domain.Model.Promotion>();

                    if (proms.Count > 0)
                    {
                        foreach (var prom in proms)
                        {
                            var svcGlob = br.options.Where(x => x.id == prom.id.ToString()).FirstOrDefault();

                            //not assignable to this tariff
                            if (prom.criteriaTariffIdentifiers == null || !prom.criteriaTariffIdentifiers.Contains(currentProduct.id))
                            {
                                continue;
                            }

                            //not found locally
                            if (svcGlob == null)
                            {
                                continue;
                            }

                            if (prom.context.HasFlag(EPromotionContext.registerMember))
                                svcGlob.businessCase |= EBusinessCase.bnt;
                            if (prom.context.HasFlag(EPromotionContext.renewContract))
                                svcGlob.businessCase |= EBusinessCase.vvl;
                            if (prom.context.HasFlag(EPromotionContext.renewContractAndChangeTarif))
                                svcGlob.businessCase |= EBusinessCase.vvltw;
                            if (prom.context.HasFlag(EPromotionContext.changeTarif))
                                svcGlob.businessCase |= EBusinessCase.tw;

                            /*
                            CheckAddService(portfolio, currentProduct, new OptionDTO()
                            {
                                id = prom.id.ToString(),
                                mandatory = prom.type == EPromotionType.inclusive,
                                businessCase = svcGlob.businessCase,
                                activationFee = svcGlob.activationFee
                            }, remoteProduct, false);
                            */

                            //svcGlob.tooltip = prom.GetTooltipp();
                            svcGlob.mandatory = prom.type == EPromotionType.inclusive;
                        }
                    }

                    br.products.Add(brandProduct);
                }

                return br;
            }
            catch (Exception e)
            {
                throw new Exception("Prepare brand otelo failed", e);
            }
        }

        void CheckAddService(
            PortfolioCache pc,
            BrandDTO brandOutput,
            ProductDTO currentProduct,
            OptionDTO service,
            TariffApi remoteProduct,
            bool addWithoutServices)
        {
            // if the product has no services at all
            if (!addWithoutServices)
            {
                var brandService = pc.brand.options.Where(x => x.id == service.id).FirstOrDefault();

                if (brandService == null)
                {
                    brandOutput.options.Add(service);
                }
            }

            var sim = HardwareClasses.items.Where(x => x.id == HardwareClasses.SIMONLY).First();

            foreach (var bc in currentProduct.businessCases.Distinct())
            {
                if (!service.businessCase.HasFlag(bc))
                    continue;

                // in the first iteration the hardware is empty so fill it
                if (currentProduct.hardware == null)
                {
                    currentProduct.hardware = HardwareClasses.items.Select(x => x.ToDTO()).ToList();
                }

                //simonly added to all BNT tariffs
                if (bc == EBusinessCase.bnt && !currentProduct.hardware.Select(x => x.id).Contains(HardwareClasses.SIMONLY))
                {
                    currentProduct.hardware.Add(sim.ToDTO());
                }

                foreach (var s in currentProduct.hardware)
                {
                    var sub = currentProduct.hardware
                        .Join(HardwareClasses.items, ss => ss.id, d => d.id, (ss, d) => new { SS = ss, D = d })
                        .Where(x => x.D.id == s.id && x.SS.businessCase == bc)
                        .Select(x => x.SS)
                        .FirstOrDefault();

                    //for WLAN box 
                    if (addWithoutServices && s.id == sim.id)
                        continue;

                    if (sub == null)
                    {
                        sub = new HardwareDTO()
                        {
                            businessCase = bc,
                            id = HardwareClasses.items.Where(x => x.id == s.id).FirstOrDefault().id,
                            options = new List<OptionDTO>()
                        };

                        currentProduct.hardware.Add(sub);
                    }

                    if (sub.options == null)
                        sub.options = new List<OptionDTO>();

                    sub.options.Add(new OptionDTO()
                    {
                        id = service.id,
                        mandatory = service.mandatory
                    });
                }
            }
        }
    }
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6
}
