namespace Light.Easy.Web.Log.Abstractions
{
    using Light.Easy.Web.Log.Domain.Filter;
    using Light.Easy.Web.Log.Domain.Models;
    using System.Threading.Tasks;

    public interface IMonitoringService
    {
        Task Log(MonitoringModel model);

        Task<MonitoringLogsFilterResponse> GetLogs(MonitoringLogsFilterCriteria model);
    }
}
