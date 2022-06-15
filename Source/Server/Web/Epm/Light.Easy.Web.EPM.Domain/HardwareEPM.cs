namespace Light.Easy.Web.EPM.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class HardwareEPM : BaseEpmFeeModel, IWithDynamicProperties
    {
        [PropertyTree(Path = "root/hardware/ui")]
        public dynamic Ui { get; set; }

        [PropertyTree(Path = "root/product/other")]
        public dynamic Other { get; set; }

        [PropertyTree(Path = "root/hardware/xml")]
        public dynamic Xml { get; set; }

        public int? Sort { get; set; }

        public EHardwareOptions HardwareOptions { get; set; }

        [JsonIgnore]
        public List<PropertyType> PropertyTypes { get; set; }

        [JsonIgnore]
        public List<IPropertyObject> PropertyValues { get; set; }
    }
}
