namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class ActivationProductSubJson
    {
        public string id { get; set; }

        [JsonProperty(PropertyName = "b")]
        public EBusinessCase businessCase { get; set; }

        [JsonProperty(PropertyName = "u")]
        public int ultracard { get; set; }

        [JsonProperty(PropertyName = "sl")]
        public List<ActivationProductSubServiceJson> services { get; set; }
    }
}
