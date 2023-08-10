namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using System.Collections.Generic;
    using System;

    [Serializable]
    public class ActivationConsent
    {
        public bool consulting1 { get; set; }
        public bool consulting2 { get; set; }
        public bool consent { get; set; }
        public object consentExisting { get; set; }
        public List<string> adChannels { get; set; }
    }
}
