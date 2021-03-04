namespace Light.Easy.Osf.Domain.Settings
{
    using System.Collections.Generic;

    public class APIsSettings
    {
        public string Url { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public object Data { get; set; }
    }
}
