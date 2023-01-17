namespace Light.Easy.Cable.Domain.Model
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    public class PortfolioProduct
    {
        public string version { get; set; }

        public string serviceCategory { get; set; }

        /// <summary>
        /// Represents the unique cable metaname
        /// </summary>
        [JsonProperty("metaname")]
        public string id { get; set; }

        public List<Element> elements { get; set; }

        public string selected { get; set; }
    }
}
