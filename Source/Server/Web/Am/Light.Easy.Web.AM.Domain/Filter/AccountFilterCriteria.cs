namespace Light.Easy.Web.Am.Domain.Filter
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;

    public class AccountFilterCriteria : FilterCriteriaPagination
    {
        public string StatusId { get; set; }

        public string RegionId { get; set; }

        public List<string> Regions => string.IsNullOrEmpty(this.RegionId) ? null : this.RegionId.Split(Defaults.DefaultListSeparator[0]).ToList();
    }

    public class AccountQueryCriteria : QueryCriteriaPagination
    {
    }

    public class AccountPropertiesCriteria : FilterCriteriaPagination
    {
    }

    public class AccountFilterResponse : FilterResponse
    {
        [JsonIgnore]
        public IList<AccountFitLevel> TempSet { get; set; }

        public IEnumerable<AccountFilterResult> Accounts { get; set; }
    }

    public class AccountQueryResponse : FilterResponse
    {
        [JsonIgnore]
        public IList<AccountFitLevel> TempSet { get; set; }

        public IEnumerable<object> Data { get; set; }
    }

    public class AccountPropertiesResponse : FilterResponse
    {
        [JsonIgnore]
        public IList<AccountFitLevel> TempSet { get; set; }

        public IEnumerable<object> Data { get; set; }
    }
}
