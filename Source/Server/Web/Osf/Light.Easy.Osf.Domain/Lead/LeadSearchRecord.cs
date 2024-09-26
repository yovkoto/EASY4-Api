namespace Light.Easy.Osf.Domain.Lead
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Models;
    using Newtonsoft.Json;

    public class LeadSearchRecord : ContainsErrorBase, IApiError
    {
        public LeadAttributes Attributes { get; set; }

        public string Id { get; set; }

        public string Status { get; set; }

        public string Salutation { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        [JsonProperty("Birthdate__c")]
        public DateTime? BirthDate { get; set; }

        [JsonProperty("Address_Id__c")]
        public string AddressId { get; set; }

        [JsonProperty("Street_Name__c")]
        public string StreetName { get; set; }

        [JsonProperty("House_Number__c")]
        public int HouseNumber { get; set; }

        [JsonProperty("Address_Addition__c")]
        public string AddressAddition { get; set; }

        public string PostalCode { get; set; }

        public string City { get; set; }

        [JsonProperty("Calls__c")]
        public string Calls { get; set; }

        [JsonProperty("Latest_Call__c")]
        public string LatestCall { get; set; }

        [JsonProperty("Follow_Up__c")]
        public string FollowUp { get; set; }

        [JsonProperty("Next_Action__c")]
        public string NextAction { get; set; }

        [JsonProperty("Provider__c")]
        public string Provider { get; set; }

        [JsonProperty("Current_Sales_Unit_Id__c")]
        public string CurrentSalesUnitId { get; set; }

        [JsonProperty("Customer_Id__c")]
        public string CustomerId { get; set; }

        [JsonProperty("Discard_Reason__c")]
        public string DiscardReason { get; set; }

        [JsonProperty("Lead_Id__c")]
        public string LeadId { get; set; }

        public string LeadSource { get; set; }

        [JsonProperty("Monthly_Rate__c")]
        public double MonthlyRate { get; set; }

        [JsonProperty("Product_Interest__c")]
        public string ProductInterest { get; set; }

        [JsonProperty("Provision_End__c")]
        public DateTime ProvisionEnd { get; set; }

        [JsonProperty("Sales_Action__c")]
        public string SalesAction { get; set; }

        [JsonProperty("Sales_Channel__c")]
        public string SalesChannel { get; set; }

        [JsonProperty("External_Id__c")]
        public string ExternalId { get; set; }

        [JsonProperty("Request_Id__c")]
        public string RequestId { get; set; }

        [JsonProperty("Order_Id__c")]
        public string OrderId { get; set; }

        [JsonProperty("Close_Date__c")]
        public DateTime? CloseDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime LastModifiedDate { get; set; }

        public string Description { get; set; }

        int IApiError.Status { get; set; }

        public string Type { get; set; }

        public string Title { get; set; }

        public ApiErrorDetail Detail { get; set; }

        public IEnumerable<string> ValidationErrors { get; set; }
    }
}