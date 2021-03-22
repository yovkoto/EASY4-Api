using Light.Easy.Booking.Domain;
using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Services.Mapping;
using Light.Easy.Domain.Shared.Models;
using Light.Easy.Models.DTO.Booking;
using Light.Easy.Web.Otelo.Domain;
using Light.Easy.Web.Otelo.Domain.Model.Store;
using Light.Easy.Web.Otelo.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Light.Easy.Web.Otelo.BusinessLogic
{
    /// <summary>
    /// This class will prepare produts, options etc for booking in the UI
    /// </summary>
    public class ProductMapper
    {
        public void PrepareProcessExistingCustomer(ProcessDTO process,
            PortfolioCache pc) {

            var cfg = this.GetConfiguration(process);

            if (cfg.RenewContractPossible)
            {
                cfg.RenewContractPossible = false;
            }

            if (cfg.RenewContractPossible)
            {
                PrepareProductSubServices(EBusinessCase.vvl,
                    cfg.TariffsVVL,
                    process.customer.contracts[0],
                    pc);
            }

            if (cfg.TariffChangePossible)
            {
                PrepareProductSubServices(EBusinessCase.tw,
                    cfg.TariffsTW,
                    process.customer.contracts[0],
                    pc);
            }

            if (cfg.RenewContractWithTariffChangePossible)
            {
                PrepareProductSubServices(EBusinessCase.vvltw,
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
        void PrepareProductSubServices(EBusinessCase bc,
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
                var apiTariff = portfolio.products.Where(x => x.id == t.tariffIdentifier).FirstOrDefault();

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
                        fee = x.activationFee.HasValue ? new Fee(x.activationFee.Value) : new Fee(x.monthlyFee.Value)
                    }).ToList();
                }

                a.products.Add(p);
            }

            contract.actions.Add(a);
        }
    }
}
