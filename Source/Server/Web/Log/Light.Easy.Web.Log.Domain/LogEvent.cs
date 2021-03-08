namespace Light.Easy.Web.Log.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public enum EEventType
    {
        info = 0,
        debug = 1,
        warning = 2,
        error = 3
    }

    /// <summary>
    /// Here will be stored system important events - e.g. log4net
    /// </summary>
    [Table("Event", Schema = LogEntityBase.DefaultSchema)]
    public class LogEvent : LogEntityBase
    {
        public LogEvent()
        {
        }

        public Guid operationId { get; set; }

        public string container { get; set; }

        public string username { get; set; }

        public EEventType type { get; set; }

        public string text { get; set; }
    }
}
