namespace Light.Easy.Osf.Domain.Settings
{
    using System.Collections.Generic;

    public class SessionSettings
    {
        public string Url { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public string Data { get; set; }
    }
}
