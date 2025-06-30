namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Store;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class BookedProduct
    {
        [JsonProperty("booked_tariff")]
        public BookedTariff BookedTariff { get; set; }

        [JsonProperty("pending_tariff")]
        public Tariff PendingTariff { get; set; }

        [JsonProperty("hardware_contracts")]
        public List<HardwareContractDTO> HardwareContracts { get; set; }

        [JsonProperty("booked_tariffoptions")]
        public List<TariffOption> BookedTariffoptions { get; set; }

        [JsonProperty("status_info")]
        public string StatusInfo { get; set; }

        [JsonProperty("active_promotions")]
        public List<Promotion> ActivePromotions { get; set; }

        [JsonProperty("tariff_change_possible")]
        public bool TariffChangePossible { get; set; }

        [JsonProperty("change_tariff_flag")]
        public bool ChangeTariffFlag { get; set; }

        [JsonProperty("renew_contract_flag")]
        public bool RenewContractFlag { get; set; }
    }

    public class BookableProducts : OperationResponse, IContainsError, IEasyCompatible
    {
        [JsonProperty("bookable_tariffs")]
        public List<BookableTariff> Tariffs { get; set; }

        [JsonProperty("bookable_tariffoptions")]
        public List<TariffOption> Options { get; set; }

        public object GetData()
        {
            foreach (var t in this.Tariffs)
            {
                t.Availability = new List<string>();

                t.BookableTariffoptions = t.Options; // == null ? null : t.options.ToDictionary(k => k.id, v => v);

                t.Availability.Add("presales");

                if (t.AvailableForContractRenewal)
                {
                    t.Availability.Add("account");
                }
            }

            return this.Tariffs;
        }
    }
}
