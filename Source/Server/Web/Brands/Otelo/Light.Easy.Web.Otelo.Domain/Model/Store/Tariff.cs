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

    /*
     * IDL: in delivery, not yet available to the customer
     * PDL: partly delivered, not completly available to the customer
     * CDL: completely delivered, product is active for the customer
     * TER: terminated, no longer available to the customer
     * SUS: suspended, option currently in sleeping state, possibly due to lack of
     */
    public enum EBookedTariffStatus
    {
        IDL, IPL, CDL, TER, SUS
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
        [JsonConverter(typeof(StringEnumConverter))]
        public EFlat phoneFlat { get; set; }

        [JsonProperty("sms_flat")]
        [JsonConverter(typeof(StringEnumConverter))]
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

    public class BookedTariff : Tariff
    {
        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty(PropertyName = "status_key")]
        public EBookedTariffStatus status { get; set; }
    }

    public class BookableTariff : Tariff 
    {
        [JsonProperty(PropertyName = "is_current_tariff")]
        public bool isCurrentTariff { get; set; }

        [JsonProperty(PropertyName = "is_current_base_tariff")]
        public bool isCurrentBaseTariff { get; set; }

        [JsonProperty(PropertyName = "available_conditions")]
        public List<AvailableCondition> availableConditions { get; set; }
    }

    public class AvailableCondition
    {
        [JsonProperty(PropertyName = "includes_hardware")]
        public bool includesHardware { get; set; }

        [JsonProperty(PropertyName = "requires_contract_renewal")]
        public bool requiresContractRenewal { get; set; }

        [JsonProperty(PropertyName = "transfer_fee")]
        public int? transferFee { get; set; }

        [JsonProperty(PropertyName = "realization_date")]
        public string realizationDate { get; set; }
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
