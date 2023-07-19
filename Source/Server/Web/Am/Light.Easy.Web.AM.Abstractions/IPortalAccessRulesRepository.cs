namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Filter;
    using System.Threading.Tasks;

    public interface IPortalAccessRulesRepository : IReadWriteRepository<PortalAccessRules>
    {
        Task<LinqFilterResponse> LinqFilter(PortalFilterCriteria model);
    }
}
