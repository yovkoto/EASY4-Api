namespace Light.Easy.Osf.Domain.Lead.Request.External
{
    using System;
    using Newtonsoft.Json;

    public class CreateLeadExternalRequest
    {
        public string Status { get; set; }

        public string LeadSource { get; set; }

        [JsonProperty("External_Id__c")]
        public string ExternalId { get; set; }

        [JsonProperty("Request_Id__c")]
        public string RequestId { get; set; }

        [JsonProperty("Creating_Sales_Unit_Id__c")]
        public string CreatingSalesUnitId { get; set; }

        public string Salutation { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        [JsonProperty("Birthdate__c")]
        public DateTime BirthDate { get; set; }

        [JsonProperty("Street_Name__c")]
        public string StreetName { get; set; }

        [JsonProperty("House_Number__c")]
        public int HouseNumber { get; set; }

        [JsonProperty("Address_Addition__c")]
        public string AddressAddition { get; set; }

        [JsonProperty("Current_Sales_Unit_Id__c")]
        public string CurrentSalesUnitId { get; set; }

        public string PostalCode { get; set; }

        public string City { get; set; }

        public string Country { get; set; }

        [JsonProperty("Customer_Id__c")]
        public string CustomerId { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        [JsonProperty("Sales_Channel__c")]
        public string SalesChannel { get; set; }

        [JsonProperty("Next_Action__c")]
        public string NextAction { get; set; }

        public string Description { get; set; }

        [JsonProperty("Product_Interest__c")]
        public string ProductInterest { get; set; }

        [JsonProperty("Provider__c")]
        public string Provider { get; set; }

        [JsonProperty("Monthly_Rate__c")]
        public double MountlyRate { get; set; }

        [JsonProperty("Provision_End__c")]
        public DateTime ProvisionEnd { get; set; }

        [JsonProperty("Consent_Version__c")]
        public int ConsentVersion { get; set; }

        [JsonProperty("Privacy_Notice_Text__c")]
        public string PrivacyNoticeText { get; set; }

        [JsonProperty("Privacy_Notice_Consent__c")]
        public bool PrivacyNoticeConsent { get; set; }

        [JsonProperty("Dev_Text__c")]
        public string DevText { get; set; }

        [JsonProperty("Adv_Text__c")]
        public string AdvText { get; set; }

        [JsonProperty("Dev_Version__c")]
        public int DevVersion { get; set; }

        [JsonProperty("Consulting_Consent__c")]
        public bool ConsultingConsent { get; set; }

        [JsonProperty("Dev_Consent__c")]
        public bool DevConsent { get; set; }

        [JsonProperty("Order_Id__c")]
        public string OrderId { get; set; }
    }
}
