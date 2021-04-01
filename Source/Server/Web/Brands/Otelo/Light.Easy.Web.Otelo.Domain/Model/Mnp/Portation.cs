namespace Light.Easy.Web.Otelo.Domain.Model.Mnp
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;

    public class Portation : Base.Person, IContainsCustomer
    {
        [JsonProperty("porting_msisdn")]
        public string msisdn { get; set; }

        [JsonProperty("network_key")]
        public string network { get; set; }

        [JsonProperty("provider_key")]
        public string provider { get; set; }

        [JsonProperty("porting_date_type")]
        public EPortingDateType portingDateType { get; set; }

        [JsonProperty("porting_consent")]
        public bool portingConsent { get; set; }

        public CustomerLogin login { get; set; }
    }
}
