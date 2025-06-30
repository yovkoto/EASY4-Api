namespace Light.Easy.Cable.Domain.Model
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;

    public class PortfolioProduct
    {
        public string version { get; set; }

        public string serviceCategory { get; set; }

        // public string metaname { get; set; }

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

        public List<Light.Easy.Cable.Domain.Model.OrderBase.Price> prices { get; set; }

        [JsonProperty(PropertyName = "properties")]
        [JsonConverter(typeof(EmptyArrayOrDictionaryConverter))]
        public Dictionary<string, PortfolioProperty> properties { get; set; } = new Dictionary<string, PortfolioProperty>();

        /// <summary>
        /// Represents the unique cable metaname
        /// </summary>
        [JsonProperty("metaname")]
        public string id { get; set; }

        public List<Light.Easy.Cable.Domain.Model.OrderBase.Element> elements { get; set; }

        public string selected { get; set; }

        public bool isAllowedByPreconditions { get; set; }

        public PortfolioProperty GetProperty(string key)
        {
            var p = this.properties.Where(x => x.Key == key).FirstOrDefault();
            return p.Value;
        }

        public string type { get; set; }

        public PortfolioProduct()
        {
            this.type = this.GetelementType();
        }

        [JsonIgnore]
        public string Name
        {
            get
            {
                var p = this.GetProperty(PortfolioProperty.PropertyName);
                return p == null ? Defaults.NA : p.value.ToString();
            }
        }

        public string GetelementType()
        {
            var p = this.GetProperty(PortfolioProperty.PropertyCostSheetTm);
            return p == null ? Defaults.NA : p.value.ToString();
        }

        public List<AvailabilityElement> GetBusElements()
        {
            return this.elements.Select(x => new AvailabilityElement()
            {
                Id = x.Metaname,
                Selected = x.Selected,
                IsAllowedByPreconditions = x.IsAllowedByPreconditions
            }).ToList();
        }
    }
}
