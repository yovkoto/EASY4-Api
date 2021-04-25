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

        public Guid OperationId { get; set; }

        public string Container { get; set; }

        public string Username { get; set; }

        public string Text { get; set; }

        public int Status { get; set; }

        public int Type { get; set; }
    }
}
