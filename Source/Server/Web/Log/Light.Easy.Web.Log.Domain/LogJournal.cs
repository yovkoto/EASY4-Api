namespace Light.Easy.Web.Log.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Journal entries will be used to provide to specific user live-time overview about the system
    /// </summary>
    [Table("Journal", Schema = LogEntityBase.DefaultSchema)]
    public class LogJournal : LogEntityBase
    {
        public LogJournal() {
        }

        public Guid operationId { get; set; }

        public string container { get; set; }

        public string username { get; set; }

        public string text { get; set; }

        public int status { get; set; }

        public int type { get; set; }
    }
}
