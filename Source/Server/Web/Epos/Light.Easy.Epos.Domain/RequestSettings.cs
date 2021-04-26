namespace Light.Easy.Epos.Domain
{
    using System;
    using System.IO;

    public class RequestSettings
    {
        public Action<Stream> Callback { get; set; }

        public int TimeoutSec { get; set; }

        public int DelaySecs { get; set; }
    }
}
