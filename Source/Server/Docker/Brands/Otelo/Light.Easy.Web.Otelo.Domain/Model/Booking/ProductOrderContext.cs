using Light.Easy.Domain.Common.Enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    public class ProductOrderContext
    {
        [JsonRequired]
        [JsonProperty("customer_ip")]
        public string customerIp { get; set; }

        [JsonRequired]
        [JsonProperty("browser_agent")]
        public string browserAgent { get; set; }

        [JsonRequired]
        [JsonProperty("retailerId")]
        public string retailerId { get; set; }

        public EMarket market { get; set; }
    }
}
