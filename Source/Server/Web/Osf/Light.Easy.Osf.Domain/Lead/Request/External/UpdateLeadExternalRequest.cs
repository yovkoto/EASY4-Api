namespace Light.Easy.Osf.Domain.Lead.Request.External
{
    using System;
    using Newtonsoft.Json;

    public class UpdateLeadExternalRequest
    {
        [JsonProperty("lastUpdateBy__c")]
        public string LastUpdateBy => "OSF";

        [JsonProperty("Current_Sales_Unit_Id__c")]
        public string CurrentSalesUnitId { get; set; }

        [JsonProperty("Follow_Up__c")]
        public DateTime? FollowUp { get; set; }

        [JsonProperty("Next_Action__c")]
        public string NextAction { get; set; }

        [JsonProperty("Provider__c")]
        public string Provider { get; set; }

        [JsonProperty("Monthly_Rate__c")]
        public double? MonthlyRate { get; set; }

        [JsonProperty("Provision_End__c")]
        public DateTime? ProvisionEnd { get; set; }

        [JsonProperty("Birthdate__c")]
        public DateTime? BirthDate { get; set; }

        [JsonProperty("Order_Id__c")]
        public string OrderId { get; set; }

        [JsonProperty("Close_Date__c")]
        public DateTime? CloseDate { get; set; }

        [JsonProperty("Discard_Reason__c")]
        public string DiscardReason { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }
    }
}
