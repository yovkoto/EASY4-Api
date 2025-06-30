namespace Light.Easy.Web.EPM.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class OptionEPM : BaseEpmFeeFamilyModel, IWithDynamicProperties
    {
        [PropertyTree(Path = "root/option/ui")]
        public dynamic Ui { get; set; }

        [PropertyTree(Path = "root/product/other")]
        public dynamic Other { get; set; }

        [JsonIgnore]
        public List<PropertyType> PropertyTypes { get; set; }

        [JsonIgnore]
        public List<IPropertyObject> PropertyValues { get; set; }

        public List<string> NotBookableWith { get; set; }

        public int RetailChannelId { get; set; }

        public int? Sort { get; set; }

        public EOptionType Type { get; set; }

        [JsonIgnore]
        public EDealerType RetailChannelIdValue
        {
            get
            {
                return (EDealerType)this.RetailChannelId;
            }
        }
    }
}
