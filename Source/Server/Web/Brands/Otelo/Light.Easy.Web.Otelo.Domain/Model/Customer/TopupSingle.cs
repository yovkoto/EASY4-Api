using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    public class TopupSingle
    {
        [JsonProperty("possible_single_topups")]
        public List<int> possible { get; set; }

        [JsonProperty("paypal_payment_allowed")]
        public bool paypalAllowed { get; set; }


        public bool paypal { get; set; }
    }
}
