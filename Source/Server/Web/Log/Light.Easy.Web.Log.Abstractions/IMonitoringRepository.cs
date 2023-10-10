namespace Light.Easy.Web.Log.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Filter;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IMonitoringRepository : IReadWriteRepository<MonitoringEntity>
    {
        Task<LinqFilterResponse> LinqFilter(MonitoringLogsFilterCriteria model);

        Task<List<string>> GetContainers();

        List<MonitoringStatusType> GetMonitoringStatuses();

        List<MonitoringType> GetMonitoringTypes();
    }
}
