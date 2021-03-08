namespace Light.Easy.Web.Log.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public enum EJournalType
    { 
        undefined = 0,
        booking = 1
    }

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

        public EJournalType type { get; set; }

        public string text { get; set; }
    }
}
