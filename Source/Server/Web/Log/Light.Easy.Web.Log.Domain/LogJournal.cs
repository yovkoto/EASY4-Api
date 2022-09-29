namespace Light.Easy.Web.Log.Domain
{
    using System;

    /// <summary>
    /// Journal entries will be used to provide to specific user live-time overview about the system
    /// </summary>
    public class LogJournal : LogEntityBase
    {
        public LogJournal()
        {
            this.Created = DateTime.Now;
        }

        public Guid OperationId { get; set; }

        public string Code { get; set; }

        public string Container { get; set; }

        public string Username { get; set; }

        public string Text { get; set; }

        public int Status { get; set; }

        public int Type { get; set; }

        public DateTime? Created { get; set; }
    }
}
