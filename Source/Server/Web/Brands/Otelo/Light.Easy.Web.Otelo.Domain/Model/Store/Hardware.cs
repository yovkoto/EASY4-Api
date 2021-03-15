using Light.Easy.Domain.Common.Attributes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    public class Hardware
    {
        [Easy3]
        [JsonProperty("name")]
        public string name { get; set; }

        [JsonProperty("hardware_class_name")]
        public string hardwareClassName { get; set; }

        [JsonProperty("hardware_class")]
        public string hardwareClass { get { return this.name; } set { this.name = value; } }

        public string imei { get; set; }

        [JsonProperty("monthly_subsidy_fee")]
        public int monthlyFee { get; set; }

        [JsonProperty("single_payment_fee")]
        public int singleFee { get; set; }
    }
}
