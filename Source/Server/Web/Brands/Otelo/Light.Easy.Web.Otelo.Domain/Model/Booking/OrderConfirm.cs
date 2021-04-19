namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using System;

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
        public EActivationType activationType { get; set; }
    }

    public class OrderConfirmed
    { 
        [JsonProperty("deferred_identification")]
        public OrderIdentification identification { get; set; }

        [JsonProperty("contract_id")]
        public string contractId { get; set; }

        [JsonProperty("customer_id")]
        public string customerId { get; set; }
    }

    public class OrderConfirmedTariffChange
    {
        [JsonProperty("execution_date")]
        public DateTime executionDate { get; set; }

        [JsonProperty("new_duration_months")]
        public bool months { get; set; }

        [JsonProperty("new_duration_days")]
        public bool days { get; set; }
    }
}
