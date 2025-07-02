namespace Light.Easy.Osf.Domain.Lead.Response
{
    using Light.Easy.Osf.Domain.Lead.Request;
    using System.Collections.Generic;

    public class SearchLeadResponseMsisdn : LeadSearchRecordBase
    {
        public List<ProductInterest> ProductInterests { get; set; }
    }
}
