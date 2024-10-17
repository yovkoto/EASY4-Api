namespace Light.Easy.Domain.Shared.Utils
{
    using System.Collections.Generic;
    using System.Linq;

    public static class LeadUtils
    {
        public static List<string> Fields = new ()
                    {
                        "Id",
                        "Status",
                        "Salutation",
                        "FirstName",
                        "LastName",
                        "Phone",
                        "Email",
                        "Birthdate__c",
                        "Address_Id__c",
                        "Street_Name__c",
                        "House_Number__c",
                        "Address_Addition__c",
                        "PostalCode",
                        "City",
                        "Calls__c",
                        "Latest_Call__c",
                        "Follow_Up__c",
                        "Next_Action__c",
                        "Provider__c",
                        "Current_Sales_Unit_Id__c",
                        "Customer_Id__c",
                        "Discard_Reason__c",
                        "Lead_Id__c",
                        "LeadSource",
                        "Monthly_Rate__c",
                        "Product_Interest__c",
                        "Provision_End__c",
                        "Sales_Action__c",
                        "Sales_Channel__c",
                        "External_Id__c",
                        "Request_Id__c",
                        "CreatedDate",
                        "LastModifiedDate",
                        "Description",
                        "Order_Id__c",
                        "Close_Date__c"
                    };

        public static List<string> Statuses = new ()
        {
            "New",
            "Working",
            "Follow Up",
            "Waiting",
        };


        public static Dictionary<string, string> GermanEnglishLeadValuesMap = new Dictionary<string, string>()
        {
            { "Mobilfunk", "Mobile" },
            { "Kabel", "Cable" },
            { "Glasfaser", "Fibre" },
            { "DSL", "DSL" },
            { "TV Connect", "TV" },
            { "GigaTV", "GigaTV" },
            { "Rückruf von TeleSales", "Call back" },
            { "Beratung zu Hause (D2D)", "Consult at home" },
            { "Rückruf für Beratung im Shop", "Await visit to retail" },
            { "E-Mail Mitteilung", "Email notification" },
        };

        public static string BuildSObjectWhereStatusClause(List<string> statuses)
        {
            if (statuses == null || statuses.Count == 0)
            {
                statuses = Statuses;
            }

            return string.Join(", ", statuses.Select(x => $"'{x}'"));
        }
    }
}
