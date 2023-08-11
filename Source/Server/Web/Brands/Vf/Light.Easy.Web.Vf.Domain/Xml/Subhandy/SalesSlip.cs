namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy
{
    using System.Xml.Serialization;
    using System;

    [Serializable]
    public class SalesSlip
    {
        [XmlElement(ElementName = "KassenzettelTyp")]
        public string Type { get; set; }
    }
}
