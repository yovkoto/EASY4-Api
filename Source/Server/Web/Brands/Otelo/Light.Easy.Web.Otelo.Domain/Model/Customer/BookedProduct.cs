namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Store;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;

    public class BookedProduct
    {
        [JsonProperty("booked_tariff")]
        public BookedTariff bookedTariff { get; set; }

        [JsonProperty("pending_tariff")]
        public Tariff pendingTariff { get; set; }

        [JsonProperty("hardware_contracts")]
        public List<HardwareContractDTO> hardwareContracts { get; set; }

        [JsonProperty("booked_tariffoptions")]
        public List<TariffOption> bookedTariffoptions { get; set; }

        [JsonProperty("status_info")]
        public string statusInfo { get; set; }

        [JsonProperty("active_promotions")]
        public List<Promotion> activePromotions { get; set; }

        [JsonProperty("tariff_change_possible")]
        public bool tariffChangePossible { get; set; }

        [JsonProperty("change_tariff_flag")]
        public bool changeTariffFlag { get; set; }

        [JsonProperty("renew_contract_flag")]
        public bool renewContractFlag { get; set; }
    }

    public class BookableProducts : OperationResponse, IContainsError, IEasyCompatible
    {
        [JsonProperty("bookable_tariffs")]
        public IEnumerable<BookableTariff> tariffs { get; set; }

        [JsonProperty("bookable_tariffoptions")]
        public IEnumerable<TariffOption> options { get; set; }

        public object GetData()
        {
            foreach (var t in this.tariffs)
            {
                t.availability = new List<string>();

                t.bookableTariffoptions = t.options; // == null ? null : t.options.ToDictionary(k => k.id, v => v);

                //todo: add the others
                t.availability.Add("presales");
            }

            return this.tariffs;
        }
    }
}
