namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Web.AM.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Filter;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IGroupMembershipService : IReadWriteService<GroupMembershipDTO>
    {
        Task<IEnumerable<GroupMembershipDTO>> GetByGroup(int groupId);

        Task<IEnumerable<GroupMembershipDTO>> GetByVoid(string groupId);

        Task<GroupMembershipFilterResponse> Filter(GroupMembershipFilterCriteria model);
    }
}
