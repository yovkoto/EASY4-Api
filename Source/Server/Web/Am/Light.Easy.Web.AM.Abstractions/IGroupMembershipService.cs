namespace Light.Easy.Web.AM.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Web.AM.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Filter;

    public interface IGroupMembershipService : IReadWriteService<GroupMembershipDTO>
    {
        Task<IEnumerable<GroupMembershipDTO>> GetByGroup(int groupId);

        Task<IEnumerable<GroupMembershipDTO>> GetByVoid(string groupId);

        Task<GroupMembershipFilterResponse> Filter(GroupMembershipFilterCriteria model);
    }
}
