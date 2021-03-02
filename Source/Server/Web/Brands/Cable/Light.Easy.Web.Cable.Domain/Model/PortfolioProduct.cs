namespace Light.Easy.Web.Cable.Domain.Model
{
    using System;
    using System.Collections.Generic;
    using System.Text;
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
    }
}
