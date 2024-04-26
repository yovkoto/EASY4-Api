namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// easy3 naming, old class used upon brand prepare to create productmaps ina dense format for the UI
    /// </summary>
    public class ActivationProductSubJson
    {
        public string Id { get; set; }

        [JsonProperty(PropertyName = "b")]
        public EBusinessCase BusinessCase { get; set; }

        [JsonProperty(PropertyName = "u")]
        public int Ultracard { get; set; }

        [JsonProperty(PropertyName = "sl")]
        public List<ActivationProductSubServiceJson> Services { get; set; }
    }

    public class ActivationProductSubServiceJson
    {
        [JsonProperty(PropertyName = "id")]
        public string Service_id { get; set; }

        [JsonProperty(PropertyName = "m", NullValueHandling = NullValueHandling.Ignore)]
        public int? Mandatory { get; set; }

        // [JsonProperty(PropertyName = "f", NullValueHandling = NullValueHandling.Ignore)]
        // public Fee Fee { get; set; }
        [JsonProperty(PropertyName = "act")]
        public int ActivationType { get; set; }

        [JsonProperty(PropertyName = "config_type", NullValueHandling = NullValueHandling.Ignore)]
        public int? ConfigTypeId { get; set; }
    }
}
