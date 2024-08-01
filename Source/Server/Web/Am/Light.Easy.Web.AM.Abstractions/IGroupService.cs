namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.AM.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Filter;
    using System.Threading.Tasks;

    public interface IGroupService : IReadWriteService<GroupDTO>
    {
        Task<LinqFilterResponse> LinqFilter(GroupFilterCriteria model);
    }
}
