using Light.Easy.Domain.Common.Enums;
using Light.Easy.Web.Otelo.Domain.Model.Store;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model
{
    public class TariffApi
    {
        [JsonProperty("tariff_identifier")]
        public int id { get; set; }

        [JsonProperty("base_tariff_id")]
        public string baseTariffId { get; set; }

        public string name { get; set; }

        public EMarket market { get; set; }

        [JsonProperty("tariffoptions")]
        public List<TariffOption> options { get; set; }
    }
}
