namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors
{
    using System;
    using System.Xml.Serialization;

    [Serializable]
    public class WarningClass
    {
        [XmlElement("Grund")]
        public string Reason { get; set; }
    }
}
