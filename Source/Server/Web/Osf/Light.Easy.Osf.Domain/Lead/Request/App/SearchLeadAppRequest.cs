namespace Light.Easy.Osf.Domain.Lead.Request.App
{
    using Light.Easy.Domain.Common.Enums;
    using System.Collections.Generic;

    public class SearchLeadAppRequest
    {
        public string Q { get; set; }

        public List<string> Fields { get; set; }

        public List<string> Statuses { get; set; }

        public int? Limit { get; set; }

        public string PostalCode { get; set; }

        public string StreetName { get; set; }

        public ELeadSearchFieldType LeadSearchFieldType { get; set; }
    }
}
