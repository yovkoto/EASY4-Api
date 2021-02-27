using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    /// <summary>
    /// Model to be used to confirm an otelo order
    /// </summary>
    public class OrderConfirm
    {
        [JsonProperty("contract_summary_confirmed")]
        public bool contractSummaryConfirmed { get; set; }

        public Consent.Consent consent { get; set; }

        [JsonProperty("delivery_type")]
        public Delivery.Delivery delivery { get; set; }
    }

    public class OrderConfirmed
    { 
        [JsonProperty("deferred_identification")]
        public OrderIdentification identification { get; set; }

        [JsonProperty("contract_id")]
        public bool contractId { get; set; }

        [JsonProperty("customer_id")]
        public bool customerId { get; set; }
    }
}
