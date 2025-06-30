namespace Light.Easy.Web.Log.Domain.Filter
{
    using Light.Easy.Domain.Shared.Models.Filter;
    using System;

    public class LinqMonitoringLogsFilterModel : ILinqFilterResponseModel
    {
        public int Id { get; set; }

        public string Container { get; set; }

        public string Username { get; set; }

        public string Text { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }

        public string Code { get; set; }

        public DateTime Created { get; set; }
    }
}
