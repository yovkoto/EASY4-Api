namespace Light.Easy.Domain.Common.Log
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class LogContextBase
    {
        public string Event { get; set; }

        public string Group { get; set; }
    }
}
