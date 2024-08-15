namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Filter;
    using System.Threading.Tasks;

    public interface IGroupMembershipRepository : IReadWriteRepository<GroupMembership>
    {
        Task<GroupMembershipFilterResponse> Filter(GroupMembershipFilterCriteria model);
    }
}
