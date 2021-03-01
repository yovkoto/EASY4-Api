using Light.Easy.Domain.Common.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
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
        public string userAgent { get; set; }

        [JsonRequired]
        [JsonProperty("retailer_id")]
        public string retailerId { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EMarket market { get; set; }
    }
}
