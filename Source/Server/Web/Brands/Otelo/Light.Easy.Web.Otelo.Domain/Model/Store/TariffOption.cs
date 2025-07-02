namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class TariffOption
    {
        [JsonProperty("tariffoption_id")]
        public string Id { get; set; }

        [JsonProperty("tariffoption_name")]
        public string Name { get; set; }

        // [JsonProperty("tariffoption_caption")]
        // public string Tooltip { get; set; }
        public int? Price { get; set; }

        [JsonProperty("not_bookable_with")]
        public IEnumerable<string> Excludes { get; set; }

        public bool Cancelable { get; set; }

        [JsonProperty("status_key")]
        public string StatusKey { get; set; }
    }
}
