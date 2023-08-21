namespace Light.Easy.Web.Otelo.Domain.Model.Validation
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public enum EPersonTypeValidation
    {
        DELIVERY,
        BILLING
    }

    public class Person : Base.Person
    {
        [JsonProperty("tariff_identifier")]
        public int TariffIdentifier { get; set; }

        [JsonProperty("retailer_id")]
        public string RetailerId { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EMarket Market { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EPersonTypeValidation Type { get; set; }
    }
}
