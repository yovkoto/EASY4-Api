namespace Light.Easy.Cable.Domain.Model
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;

    public class PortfolioProduct
    {
        public PortfolioProduct()
        {
            this.Type = this.GetElementType();
        }

        public string Version { get; set; }

        public string ServiceCategory { get; set; }

        public bool Mandatory { get; set; }
        /// <summary>
        /// will hold information for osfkey
        /// </summary>
        public string ProductCode { get; set; }

        public bool Available { get; set; }

        /// <summary>
        /// will hold information if the product is a kabel product or an unity product
        /// </summary>
        public string BusinessUnitId { get; set; }

        public bool Approved { get; set; }

        public List<OrderBase.Price> Prices { get; set; }

        [JsonProperty(PropertyName = "properties")]
        [JsonConverter(typeof(EmptyArrayOrDictionaryConverter))]
        public Dictionary<string, PortfolioProperty> Properties { get; set; } = new Dictionary<string, PortfolioProperty>();

        /// <summary>
        /// Represents the unique cable metaname
        /// </summary>
        [JsonProperty("metaname")]
        public string Id { get; set; }

        public List<OrderBase.Element> Elements { get; set; }

        public List<object> Excludes { get; set; }

        public string Selected { get; set; }

        public bool IsAllowedByPreconditions { get; set; }

        public string Type { get; set; }

        [JsonIgnore]
        public string Name
        {
            get
            {
                var p = this.GetProperty(PortfolioProperty.PropertyName);
                return p == null ? Defaults.NA : p.value.ToString();
            }
        }

        public List<AvailabilityElement> GetBusElements()
        {
            return this.Elements.Select(x => new AvailabilityElement()
            {
                Id = x.Metaname,
                Selected = x.Selected,
                IsAllowedByPreconditions = x.IsAllowedByPreconditions,
            }).ToList();
        }

        private PortfolioProperty GetProperty(string key) => this.Properties.FirstOrDefault(x => x.Key == key).Value;

        private string GetElementType()
        {
            var p = this.GetProperty(PortfolioProperty.PropertyCostSheetTm);
            return p == null ? Defaults.NA : p.value.ToString();
        }
    }
}
