namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors
{
    using System.Xml.Serialization;
    using System;

    [Serializable]
    public class WarningClass
    {
        [XmlElement("Grund")]
        public string Reason { get; set; }
    }
}
