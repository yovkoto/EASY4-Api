using System;

namespace Light.Easy.Srg.Web.Hubs
{
    public class HubInfo
    {
        public string Url { get; set; }
        public Type HubListenerType { get; set; }
        public Type HubSenderType { get; set; }
    }
}
