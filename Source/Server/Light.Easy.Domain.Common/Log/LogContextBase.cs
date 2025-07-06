namespace Light.Easy.Domain.Common.Log
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class LogContextBase
    {
        public LogContextBase(string ev, string group)
        {
            this.Event = ev;

            this.Group = group;
        }

        public string Event { get; set; }

        public string Group { get; set; }
    }

    public enum ELogLevel
    {
        Trace = 0,
        Debug = 1,
        Info = 2,
        Warning = 3,
        Error = 4,
        Critical = 5,
    }
}
