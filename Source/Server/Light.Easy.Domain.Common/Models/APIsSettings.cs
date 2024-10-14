namespace Light.Easy.Domain.Common.Models
{
    using System.Collections.Generic;

    public class APIsSettings
    {
        public string Key { get; set; }

        public string Url { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public object Data { get; set; }
    }
}
