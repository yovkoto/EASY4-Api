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

        public string imei { get; set; }
    }
}
