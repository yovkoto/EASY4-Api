namespace Light.Easy.Web.AM.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.AM.Domain.DTO;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class GroupMembershipFilterCriteria : FilterCriteriaPagination
    {
        public int GroupId { get; set; }
    }

    public class GroupMembershipFilterResponse : FilterResponse
    {
        [JsonIgnore]
        public IList<GroupMembershipFit> TempSet { get; set; }

        public List<GroupMembershipDTO> GroupMemberships { get; set; }
    }

    public class GroupMembershipFit
    {
        public int Id { get; set; }
    }
}
