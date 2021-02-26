namespace Light.Easy.Osf.Domain.Settings
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class SessionSettings
    {
        public string Url { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public string Data { get; set; }
    }
}
