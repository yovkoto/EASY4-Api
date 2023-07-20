namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.Filter;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IPortalAccessRulesService : IReadWriteService<PortalAccessRules>
    {
        Task<List<object>> GetWorkingHours();

        Task<List<object>> GetWorkingDays();

        Task<PortalAccessRules> Add(PortalAccessRules entity);

        Task Remove(PortalAccessRulesDTO entity);

        Task<LinqFilterResponse> LinqFilter(PortalFilterCriteria model);

        Task<IEnumerable<object>> GetRoleNames();
    }
}
