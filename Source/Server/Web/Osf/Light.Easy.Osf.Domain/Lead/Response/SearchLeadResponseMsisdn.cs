namespace Light.Easy.Osf.Domain.Lead.Response
{
    using System.Collections.Generic;
    using Light.Easy.Osf.Domain.Lead.Request;

    public class SearchLeadResponseMsisdn : LeadSearchRecordBase
    {
        public List<ProductInterest> ProductInterests { get; set; }
    }
}
