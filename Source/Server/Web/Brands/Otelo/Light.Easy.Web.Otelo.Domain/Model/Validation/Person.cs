using Light.Easy.Domain.Common.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Validation
{
    public enum EPersonTypeValidation {
        DELIVERY, BILLING
    }

    public class Person : Base.Person
    {
        [JsonProperty("tariff_identifier")]
        public int tariffIdentifier { get; set; }

        [JsonProperty("retailer_id")]
        public string retailerId { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EMarket market { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EPersonTypeValidation type { get; set; }
    }
}
