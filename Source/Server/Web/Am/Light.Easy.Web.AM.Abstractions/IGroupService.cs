namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.AM.Domain.DTO;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.AM.Domain.Filter;

    public interface IGroupService : IReadWriteService<GroupDTO>
    {
        public Task<IEnumerable<ListBase<int>>> GetGroupTypes();
        Task<LinqFilterResponse> LinqFilter(GroupFilterCriteria model);
    }
}
