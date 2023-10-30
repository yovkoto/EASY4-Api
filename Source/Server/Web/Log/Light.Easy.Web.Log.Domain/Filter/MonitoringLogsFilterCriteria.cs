namespace Light.Easy.Web.Log.Domain.Filter
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Log.Domain.Models;

    public class MonitoringLogsFilterCriteria : FilterCriteriaPagination
    {
        public string Container { get; set; }

        public EMonitoringType Type { get; set; }

        public EMonitoringStatus Status { get; set; }
    }

    public class MonitoringLogsFilterResponse : FilterResponse
    {
        public IEnumerable<MonitoringEntity> Logs { get; set; }
    }
}
