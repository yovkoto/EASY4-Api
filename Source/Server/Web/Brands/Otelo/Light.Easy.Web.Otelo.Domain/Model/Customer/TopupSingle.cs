namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class TopupSingle
    {
        [JsonProperty("possible_single_topups")]
        public List<int> possible { get; set; }

        [JsonProperty("paypal_payment_allowed")]
        public bool paypalAllowed { get; set; }


        public bool paypal { get; set; }
    }
}
