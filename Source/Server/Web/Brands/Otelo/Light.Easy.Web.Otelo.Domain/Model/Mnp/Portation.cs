namespace Light.Easy.Web.Otelo.Domain.Model.Mnp
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class Portation : Base.Person, IContainsCustomer
    {
        [JsonProperty("porting_msisdn")]
        public string Msisdn { get; set; }

        [JsonProperty("network_key")]
        public string Network { get; set; }

        [JsonProperty("provider_key")]
        public string Provider { get; set; }

        [JsonProperty("porting_date_type")]
        [JsonConverter(typeof(StringEnumConverter))]
        public EPortingDateType PortingDateType { get; set; }

        [JsonProperty("porting_consent")]
        public bool PortingConsent { get; set; }

        public CustomerLogin Login { get; set; }
    }
}
