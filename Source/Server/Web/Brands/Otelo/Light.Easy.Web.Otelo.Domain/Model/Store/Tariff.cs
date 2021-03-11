namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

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
    }
}
