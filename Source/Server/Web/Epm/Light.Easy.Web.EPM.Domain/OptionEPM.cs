namespace Light.Easy.Web.EPM.Domain
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OptionEPM : BaseEpmFeeModel, IWithDynamicProperties
    {
        [PropertyTree(Path = "root/option/ui")]
        public dynamic Ui { get; set; }

        [PropertyTree(Path = "root/product/other")]
        public dynamic Other { get; set; }

        [JsonIgnore]
        public List<PropertyType> PropertyTypes { get; set; }

        [JsonIgnore]
        public List<IPropertyObject> PropertyValues { get; set; }
    }
}
