using Light.Easy.Models.DTO.Booking;
using Light.Easy.Web.Otelo.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Light.Easy.Web.Otelo.BusinessLogic
{
    public class Transform
    {
        /*
        public void PrepareProcessExistingCustomer(ProcessDTO process) {
            foreach (var c in process.customer.contracts)
            { 
                foreach(var p in)
            }
        }

        public ContractConfiguration GetConfiguration(ProcessDTO process)
        {
            var contract = process.customer.contracts[0];
            var bookable = contract.bookableProducts;
            var booked = contract.bookedProduct;

            ContractConfiguration config = new ContractConfiguration()
            {
                //compatibility so set VVLTarif to current Tariff
                targetVvlTariff = contract.bookedProduct.id 
            };

            if (bookable != null && bookable.Count() > 0)
            {
                config.TariffsSR = bookable
                    .Where(x => x.requiresContractRenewal && x.isCurrent && !x.includesHardware)
                    .ToList();

                config.RemoveSubPossible = config.TariffsSR.Count > 0;

                config.TariffsVVL = bookable
                    .Where(x => x.requiresContractRenewal && x.isCurrent)
                    .ToList();

                config.RenewContracPossible = config.TariffsVVL.Count > 0;

                config.TariffsVVLTW = bookable
                    .Where(x => x.requiresContractRenewal && !x.isCurrent)
                    .ToList();

                config.renewContractWithTariffChangePossible = config.TariffsVVLTW.Count > 0;

                config.TariffsTW = bookable
                    .Where(x => x.DoesNotRequiresContractRenewal && !x.isCurrent && !x.IsCurrentBaseTariff)
                    .ToList();

                config.TariffChangePossible = config.TariffsTW.Count > 0;
            }

            if (!booked.TariffChangePossible)
            {
                config.TariffChangePossible = config.renewContractWithTariffChangePossible = false;
            }

            if (Booked.Tariff.ChangeTariffFlag)
            {
                config.RemoveSubPossible = config.RenewContracPossible = config.TariffChangePossible = config.RenewContractWithTariffChangePossible = false;
            }

            return config;
        }
        */
    }
}
