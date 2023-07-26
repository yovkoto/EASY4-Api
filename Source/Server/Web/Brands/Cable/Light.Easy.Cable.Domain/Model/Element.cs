namespace Light.Easy.Cable.Domain.Model
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;

    public enum EElementType
    {
        undefined = 0,
        Optionen = 1,
        Devices = 3
    }

    public class Element
    {
        public Element()
        {
            this.prices = new List<Light.Easy.Cable.Domain.Model.OrderBase.Price>();
            this.elements = new List<Light.Easy.Cable.Domain.Model.OrderBase.Element>();
        }

        public string GetelementType()
        {
            var p = this.GetProperty(PortfolioProperty.PropertyCostSheetTm);

            return p == null ? Defaults.NA : p.value.ToString();
        }

        public string type { get; set; }

        public string metaname { get; set; }

        public string selected { get; set; }

        public bool available { get; set; }

        public List<string> excludes { get; set; }

        public bool isAllowedByPreconditions { get; set; }

        public string productId { get; set; }

        public bool? mandatory { get; set; }

        public List<Light.Easy.Cable.Domain.Model.OrderBase.Price> prices { get; set; }

        public List<Light.Easy.Cable.Domain.Model.OrderBase.Element> elements { get; set; }

        public string businessUnitId { get; set; }

        public string productCode { get; set; } // osfkey

        private Dictionary<string, PortfolioProperty> _properties { get; set; } = new Dictionary<string, PortfolioProperty>();

        [JsonProperty(PropertyName = "properties")]
        [JsonConverter(typeof(EmptyArrayOrDictionaryConverter))]
        public Dictionary<string, PortfolioProperty> properties
        {
            get { return this._properties; }

            set
            {
                this._properties = value;
                this.type = this.GetelementType();
            }
        }

        public PortfolioProperty GetProperty(string key)
        {
            var p = this.properties.Where(x => x.Key == key).FirstOrDefault();
            return p.Value;
        }

        public string name
        {
            get
            {
                var p = this.GetProperty(PortfolioProperty.PropertyName);
                return p == null ? Defaults.NA : p.value.ToString();
            }
        }

        [JsonIgnore]
        public string SheetTm
        {
            get
            {
                var p = this.GetProperty(PortfolioProperty.PropertyCostSheetTm);
                return p == null ? Defaults.NA : p.value.ToString();
            }
        }

        [JsonIgnore]
        public EElementType ElementType
        {
            get
            {
                string tm = this.SheetTm;

                if (tm == EElementType.Devices.ToString())
                {
                    return EElementType.Devices;
                }

                if (tm == EElementType.Optionen.ToString())
                {
                    return EElementType.Optionen;
                }

                return EElementType.undefined;
            }
        }
    }

}
