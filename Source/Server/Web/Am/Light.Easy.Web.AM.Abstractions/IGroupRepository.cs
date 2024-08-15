namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.AM.Domain;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Web.AM.Domain.Filter;

    public interface IGroupRepository : IReadWriteRepository<Group>
    {
        Task<LinqFilterResponse> LinqFilter(GroupFilterCriteria model);
    }
}
