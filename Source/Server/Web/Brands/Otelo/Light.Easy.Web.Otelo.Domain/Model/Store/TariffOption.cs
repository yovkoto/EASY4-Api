using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    public class TariffOption
    {
        [JsonProperty("tariffoption_id")]
        public string id { get; set; }

        [JsonProperty("tariffoption_name")]
        public string name { get; set; }
    }

}
