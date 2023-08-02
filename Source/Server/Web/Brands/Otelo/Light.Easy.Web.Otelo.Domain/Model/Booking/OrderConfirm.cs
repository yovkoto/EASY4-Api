namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using System;
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;

    /// <summary>
    /// Model to be used to confirm an otelo order
    /// </summary>
    public class OrderConfirm
    {
        [JsonProperty("contract_summary_confirmed")]
        public bool ContractSummaryConfirmed { get; set; }

        public Consent.OrderingConsent Consent { get; set; }

        [JsonProperty("delivery_type")]
        public Delivery.Delivery Delivery { get; set; }

        [JsonIgnore]
        public string Msisdn { get; set; }

        [JsonIgnore]
        public string ProcessId { get; set; }

        [JsonIgnore]
        public EActivationType ActivationType { get; set; }
    }

    public class OrderConfirmed
    { 
        [JsonProperty("deferred_identification")]
        public OrderIdentification Identification { get; set; }

        [JsonProperty("contract_id")]
        public string ContractId { get; set; }

        [JsonProperty("porting_contract_id")]
        public string PortingContractId { get; set; }

        [JsonProperty("customer_id")]
        public string CustomerId { get; set; }
    }

    public class OrderConfirmedTariffChange
    {
        [JsonProperty("execution_date")]
        public DateTime ExecutionDate { get; set; }

        [JsonProperty("new_duration_months")]
        public bool Months { get; set; }

        [JsonProperty("new_duration_days")]
        public bool Days { get; set; }
    }
}
