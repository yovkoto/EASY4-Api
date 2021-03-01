using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Log.Domain
{
    public class LogEntityBase : BaseEntity<int>
    {
        public const string DefaultSchema = "log";

        public DateTime changed => DateTime.Now;

        public DateTime started { get; set; }

        public DateTime? ended { get; set; }
    }
}
