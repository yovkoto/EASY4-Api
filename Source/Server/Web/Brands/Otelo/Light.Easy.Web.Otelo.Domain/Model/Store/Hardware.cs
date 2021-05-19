namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    using Light.Easy.Domain.Common.Attributes;
    using Newtonsoft.Json;

    public class Hardware
    {
        [Easy3]
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("hardware_class")]
        public string HardwareClass { get; set; }

        // used for magma api calls
        [JsonProperty("hardware_class_name")]
        public string HardwareClassName { get; set; }

        public string Imei { get; set; }

        [JsonProperty("monthly_subsidy_fee")]
        public int MonthlyFee { get; set; }

        [JsonProperty("single_payment_fee")]
        public int SingleFee { get; set; }
    }
}
