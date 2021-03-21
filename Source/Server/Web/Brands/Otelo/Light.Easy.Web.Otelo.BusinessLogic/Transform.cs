using Light.Easy.Booking.Domain;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Services.Mapping;
using Light.Easy.Models.DTO.Booking;
using Light.Easy.Web.Otelo.Domain.Model.Store;
using Light.Easy.Web.Otelo.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Light.Easy.Web.Otelo.BusinessLogic
{
    public class Transform
    {
        public void PrepareProcessExistingCustomer(ProcessDTO process, 
            BrandDTO epmData) {
            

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
    }
}
