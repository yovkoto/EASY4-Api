namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Newtonsoft.Json;

    /// <summary>
    /// Model to be used to confirm an otelo order
    /// </summary>
    public class OrderConfirm
    {
        [JsonProperty("contract_summary_confirmed")]
        public bool contractSummaryConfirmed { get; set; }

        public Consent.OrderingConsent consent { get; set; }

        [JsonProperty("delivery_type")]
        public Delivery.Delivery delivery { get; set; }

        [JsonIgnore]
        public string msisdn { get; set; }

        [JsonIgnore]
        public string processId { get; set; }

        [JsonIgnore]
        public EOrderType orderType { get; set; }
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
