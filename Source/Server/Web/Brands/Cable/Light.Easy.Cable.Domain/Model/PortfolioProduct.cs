namespace Light.Easy.Cable.Domain.Model
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    public class PortfolioProduct
    {
        public string version { get; set; }

        public string serviceCategory { get; set; }
        //public string metaname { get; set; }
        /// <summary>
        /// will hold information for osfkey
        /// </summary>
        public string productCode { get; set; }
        public bool available { get; set; }
        /// <summary>
        /// will hold information if the product is a kabel product or an unity product
        /// </summary>
        public string businessUnitId { get; set; }
        public bool approved { get; set; }
        /// <summary>
        /// Represents the unique cable metaname
        /// </summary>
        [JsonProperty("metaname")]
        public string id { get; set; }

        public List<Element> elements { get; set; }

        public string selected { get; set; }
    }
}
