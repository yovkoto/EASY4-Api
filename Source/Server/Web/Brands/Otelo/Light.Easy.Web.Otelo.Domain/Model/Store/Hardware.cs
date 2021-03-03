using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    public class Hardware
    {
        [JsonProperty("hardware_class_name")]
        public string hardwareClassName { get; set; }

        [JsonProperty("hardware_class")]
        public string hardwareClass { get; set; }

        public string imei { get; set; }

        [JsonProperty("monthly_subsidy_fee")]
        public int monthlyFee { get; set; }

        [JsonProperty("single_payment_fee")]
        public int singleFee { get; set; }
    }
}
