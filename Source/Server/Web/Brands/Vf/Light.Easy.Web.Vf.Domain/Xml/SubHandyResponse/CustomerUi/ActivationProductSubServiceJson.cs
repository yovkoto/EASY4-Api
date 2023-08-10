namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using Newtonsoft.Json;

    public class ActivationProductSubServiceJson
    {
        [JsonProperty(PropertyName = "id")]
        public string service_id { get; set; }

        [JsonProperty(PropertyName = "m", NullValueHandling = NullValueHandling.Ignore)]
        public int? mandatory { get; set; }

        [JsonProperty(PropertyName = "f", NullValueHandling = NullValueHandling.Ignore)]
        public Fee fee { get; set; }

        [JsonProperty(PropertyName = "act")]
        public int activationType { get; set; }
    }
}
