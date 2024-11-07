namespace Light.Easy.Osf.Domain.Lead
{
    using System;
    using Newtonsoft.Json;

    public class LeadSearchRecord : LeadSearchRecordBase
    {
        [JsonProperty("Product_Interest__c")]
        public string ProductInterest { get; set; }

        [JsonProperty("Next_Action__c")]
        public string NextAction { get; set; }

        [JsonProperty("Provider__c")]
        public string Provider { get; set; }

        [JsonProperty("Monthly_Rate__c")]
        public double MonthlyRate { get; set; }

        [JsonProperty("Provision_End__c")]
        public DateTime? ProvisionEnd { get; set; }
    }
}