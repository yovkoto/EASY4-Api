namespace Light.Easy.Web.Log.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("WebRequest", Schema = LogEntityBase.DefaultSchema)]
    public class LogWebRequest : LogEntityBase
    {
        public LogWebRequest() {
            this.started = DateTime.Now;
            this.changed = DateTime.Now;
        }

        public Guid operationId { get; set; }

        public string container { get; set; }

        public string username { get; set; }

        public string request { get; set; }

        public string response { get; set; }

        public string requestHeaders { get; set; }

        public string responseHeaders { get; set; }

        public int httpCode { get; set; }

        public string method { get; set; }

        public int detailCode { get; set; }

        public string url { get; set; }
    }
}
