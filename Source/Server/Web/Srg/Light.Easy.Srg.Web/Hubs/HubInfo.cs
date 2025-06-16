using System;

namespace Light.Easy.Srg.Web.Hubs
{
    public class HubInfo
    {
        public string Url { get; set; }
        public Type HubType { get; set; }
        public Type HubWrapperType { get; set; }
    }
}
