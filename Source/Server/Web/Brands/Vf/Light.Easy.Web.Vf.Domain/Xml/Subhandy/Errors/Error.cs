namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors
{
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class Error
    {
        [XmlElement("Fehlernummer")]
        public string ErrorNumber { get; set; }
        [XmlElement("Fehlertext")]
        public string ErrorText { get; set; }
    }
}
