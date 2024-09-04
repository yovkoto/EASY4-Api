namespace Light.Easy.Osf.Domain.Lead.Response
{
    using System.Collections.Generic;

    public class SearchLeadResponseMsisdn : LeadSearchRecord
    {
        public List<string> ProductInterests { get; set; }
    }
}
