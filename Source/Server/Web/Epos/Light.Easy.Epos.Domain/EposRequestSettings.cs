namespace Light.Easy.Epos.Domain
{
    using System;
    using System.IO;

    public class EposRequestSettings : RequestCallbackSettings
    {
    }

    public class RequestCallbackSettings
    {
        public string CallbackUrl { get; set; }
    }
}
