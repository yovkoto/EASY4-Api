namespace Light.Easy.Web.Log.Abstractions
{
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Log.Domain.Filter;
    using Light.Easy.Web.Log.Domain.Models;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IMonitoringService
    {
        Task Log(MonitoringModel model);

        Task<MonitoringLogsFilterResponse> GetLogs(MonitoringLogsFilterCriteria model);

        Task<LinqFilterResponse> LinqFilter(MonitoringLogsFilterCriteria model);

        Task<List<string>> GetContainers();
    }
}
