namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Attributes;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public enum EFlat
    {
        none, otelo, community, festnetz, otelo_festnetz, all
    }

    public class Tariff : Store.Product
    {
        [JsonProperty("base_tariff_id")]
        public string baseTariffId { get; set; }

        [JsonProperty("base_tariff_name")]
        public string baseTariffName { get; set; }

        [JsonProperty("basic_fee")]
        public int basicFee { get; set; }

        [JsonProperty("phone_flat")]
        public EFlat phoneFlat { get; set; }

        [JsonProperty("sms_flat")]
        public EFlat smsFlat { get; set; }

        [JsonProperty("contract_period")]
        public int contractPeriod { get; set; }

        public Base.Runtime runtime { get; set; }

        [JsonProperty("hardware_classes")]
        public List<Store.Hardware> hardwareClasses { get; set; }

        public List<Store.Article> articles { get; set; }

        [JsonProperty("tariffOptions")]
        public List<TariffOption> tariffOptions { get; set; }

        [JsonProperty("availability_restrictions")]
        public AvailabilityRestrictions availabilityRestrictions { get; set; }

        [JsonProperty("available_for_contract_renewal")]
        public bool availableForContractRenewal { get; set; }

        [Easy3]
        public List<string> availability { get; set; }

        [Easy3]
        [JsonProperty("bookable_tariffoptions")]
        public Dictionary<string, TariffOption> bookableTariffoptions { get; set; }
    }

    public enum EAvailabilityMnp
    {
        NO_MNP, MNP, MNP_RESTRICTED_PROVIDER
    }

    public class AvailabilityRestrictions
    {
        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty("criteria_mnp")]
        public EAvailabilityMnp mnp { get; set; }
    }
}
