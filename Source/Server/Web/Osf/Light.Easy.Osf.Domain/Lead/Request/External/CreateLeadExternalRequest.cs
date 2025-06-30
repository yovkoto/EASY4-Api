namespace Light.Easy.Osf.Domain.Lead.Request.External
{
    using Newtonsoft.Json;
    using System;

    public class CreateLeadExternalRequest : CreateLeadBaseRequest, ICreateLeadExternal
    {
        [JsonProperty("Product_Interest__c")]
        public string ProductInterest { get; set; }

        [JsonProperty("Next_Action__c")]
        public string NextAction { get; set; }

        [JsonProperty("Provider__c")]
        public string Provider { get; set; }

        [JsonProperty("Monthly_Rate__c")]
        public double? MonthlyRate { get; set; }

        [JsonProperty("Provision_End__c")]
        public DateTime? ProvisionEnd { get; set; }

        [JsonProperty("Sales_Channel__c")]
        public string SalesChannel { get; set; }
    }
}
