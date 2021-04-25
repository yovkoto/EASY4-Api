namespace Light.Easy.Web.Log.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("WebRequest", Schema = LogEntityBase.DefaultSchema)]
    public class LogWebRequest : LogEntityBase
    {
        public LogWebRequest()
        {
            this.Started = DateTime.Now;
            this.Changed = DateTime.Now;
        }

        public DateTime Changed { get; set; }

        public DateTime Started { get; set; }

        public DateTime? Ended { get; set; }

        public Guid OperationId { get; set; }

        public Guid? ParentId { get; set; }

        public string Container { get; set; }

        public string Username { get; set; }

        public string Request { get; set; }

        public string Response { get; set; }

        public string RequestHeaders { get; set; }

        public string ResponseHeaders { get; set; }

        public int HttpCode { get; set; }

        public string Method { get; set; }

        public string DetailCode { get; set; }

        public string Url { get; set; }
    }
}
