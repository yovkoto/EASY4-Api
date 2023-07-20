namespace Light.Easy.Web.AM.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Filter;

    public interface IPortalAccessRulesRepository : IReadWriteRepository<PortalAccessRules>
    {
        Task<LinqFilterResponse> LinqFilter(PortalFilterCriteria model);
    }
}
