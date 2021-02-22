using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model
{
    public class Tariff 
    {
        [JsonProperty("tariff_identifier")]
        public int id { get; set; }

        [JsonProperty("base_tariff_id")]
        public string baseTariffId { get; set; }

        public string name { get; set; }
    }
}
