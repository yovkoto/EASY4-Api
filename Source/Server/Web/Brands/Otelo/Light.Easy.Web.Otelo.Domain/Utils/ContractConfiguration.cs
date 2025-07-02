namespace Light.Easy.Web.Otelo.Domain.Utils
{
    using Light.Easy.Web.Otelo.Domain.Model.Store;
    using System.Collections.Generic;

    public enum ETariffProcess
    {
        ECVVL = 11,
        ECTW = 12,
        ECVVLTW = 13,
        ECSR = 14,
    }

    public class ContractConfiguration
    {
        public string TargetVvlTariff { get; set; }

        public bool VVLSimOnlyDisabled { get; set; } = false;

        public bool TWSimOnlyDisabled { get; set; } = false;

        public bool IsValid { get; private set; }

        public bool RenewContractPossible { get; set; }

        public bool TariffChangePossible { get; set; }

        public bool RemoveSubPossible { get; set; }

        public bool InAvailableTariffs { get; set; }

        public bool RenewContractWithTariffChangePossible { get; set; }

        public List<BookableTariff> TariffsVVL { get; set; }

        public List<BookableTariff> TariffsVVLTW { get; set; }

        public List<BookableTariff> TariffsTW { get; set; }

        public List<BookableTariff> TariffsSR { get; set; }

        public List<BookableTariff> TariffsAll
        {
            get
            {
                List<BookableTariff> res = new List<BookableTariff>();

                if (this.TariffsVVL != null)
                {
                    res.AddRange(this.TariffsVVL);
                }

                if (this.TariffsVVLTW != null)
                {
                    res.AddRange(this.TariffsVVLTW);
                }

                if (this.TariffsTW != null)
                {
                    res.AddRange(this.TariffsTW);
                }

                if (this.TariffsSR != null)
                {
                    res.AddRange(this.TariffsSR);
                }

                return res;
            }
        }
    }
}
