using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Log.Domain
{
    public class LogWebRequest : LogEntityBase
    {
        public string Username { get; set; }

        public string RequestBody { get; set; }

        public string RequestAnswer { get; set; }

        public int HttpStatusCode { get; set; }
    }
}
