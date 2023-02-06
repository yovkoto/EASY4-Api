namespace Light.Easy.Web.Am.Domain.Filter
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class AccountFilterCriteria : FilterCriteriaPagination
    {
        public string StatusId { get; set; }

        public List<string> Regions { get; set; }
    }

    public class AccountFilterResponse : FilterResponse
    { 
        [JsonIgnore]
        public IList<AccountFitLevel> TempSet { get; set; }

        public IEnumerable<AccountFilterResult> Accounts { get; set; }
    }
}
