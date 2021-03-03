using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Web.Log.Domain
{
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

        public int httpCode { get; set; }

        public string method { get; set; }

        public int detailCode { get; set; }

        public string url { get; set; }
    }
}
