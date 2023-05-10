namespace Light.Easy.Web.Log.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Log.Domain.Models;
    using System.Collections.Generic;

    public class MonitoringLogsFilterCriteria : FilterCriteriaPagination
    {
    }

    public class MonitoringLogsFilterResponse : FilterResponse
    {
        public IEnumerable<MonitoringModel> Logs { get; set; }
    }
}
