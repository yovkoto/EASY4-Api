namespace Light.Easy.Osf.Domain.Lead.Request
{
    using Newtonsoft.Json;
    using System;

    public class ProductInterest
    {
        public string Key { get; set; }

        public string LeadId { get; set; }

        public string NextAction { get; set; }

        public string Provider { get; set; }

        public double? MonthlyRate { get; set; }

        public DateTime? ProvisionEnd { get; set; }

        [JsonProperty("Sales_Channel__c")]
        public string SalesChannel { get; set; }
    }
}
