namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.AM.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Filter;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IGroupService : IReadWriteService<GroupDTO>
    {
        public Task<IEnumerable<ListBase<int>>> GetGroupTypes();
        Task<LinqFilterResponse> LinqFilter(GroupFilterCriteria model);
    }
}
