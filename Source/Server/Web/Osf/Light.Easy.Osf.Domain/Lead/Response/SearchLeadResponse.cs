namespace Light.Easy.Osf.Domain.Lead.Response
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Models;

    public class SearchLeadResponse : ContainsErrorBase, IApiError
    {
        public List<LeadSearchRecord> SearchRecords { get; set; }

        public int Status { get; set; }

        public string Type { get; set; }

        public string Title { get; set; }

        public ApiErrorDetail Detail { get; set; }

        public IEnumerable<string> ValidationErrors { get; set; }
    }
}
