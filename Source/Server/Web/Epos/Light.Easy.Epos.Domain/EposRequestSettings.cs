namespace Light.Easy.Epos.Domain
{
    using System;
    using System.IO;

    public class EposRequestSettings : RequestCallbackSettings
    {
        public Action<EposResponse<Stream>> Callback { get; set; }
    }

    public class RequestCallbackSettings
    {
        public string CallbackUrl { get; set; }

        public int TimeoutSec { get; set; }

        public int DelaySecs { get; set; }
    }
}
