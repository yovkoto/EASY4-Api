using Light.Easy.Booking.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Light.Easy.Domain.Data.DTO;

namespace Light.Easy.Web.Otelo.Domain.Utils
{
    public enum ETariffProcess
    {
        ECVVL = 11,
        ECTW = 12,
        ECVVLTW = 13,
        ECSR = 14,
    }

    public class ContractConfiguration
    {
        public string targetVvlTariff { get; set; }

        public bool VVLSimOnlyDisabled { get; set; } = false;

        public bool TWSimOnlyDisabled { get; set; } = false;

        public bool IsValid { get; private set; }

        public bool RenewContracPossible { get; set; }

        public bool TariffChangePossible { get; set; }

        public bool RemoveSubPossible { get; set; }

        public bool InAvailableTariffs { get; set; }

        public bool renewContractWithTariffChangePossible { get; set; }

        public List<BookableProduct> TariffsVVL { get; set; }

        public List<BookableProduct> TariffsVVLTW { get; set; }

        public List<BookableProduct> TariffsTW { get; set; }

        public List<BookableProduct> TariffsSR { get; set; }

        public Dictionary<string, string> GetTariffs(ETariffProcess process)
        {
            List<BookableProduct> bookable = new List<BookableProduct>();

            switch (process)
            {
                case ETariffProcess.ECSR:
                    bookable = this.TariffsSR;
                    break;
                case ETariffProcess.ECTW:
                    bookable = this.TariffsTW;
                    break;
                case ETariffProcess.ECVVLTW:
                    bookable = this.TariffsVVLTW;
                    break;
                case ETariffProcess.ECVVL:
                    bookable = this.TariffsVVL;
                    break;
            }

            //todo: add name if needed
            return bookable.ToDictionary(k => k.productId, v => v.productId);
        }

        public List<BookableProduct> TariffsAll
        {
            get
            {
                List<BookableProduct> res = new List<BookableProduct>();

                if (TariffsVVL != null)
                    res.AddRange(TariffsVVL);
                if (TariffsVVLTW != null)
                    res.AddRange(TariffsVVLTW);
                if (TariffsTW != null)
                    res.AddRange(TariffsTW);
                if (TariffsSR != null)
                    res.AddRange(TariffsSR);

                return res;
            }
        }
    }
}
