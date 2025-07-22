namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy
{
    using System;
    using System.Xml.Serialization;

    [Serializable]
    public class SalesSlip
    {
        [XmlElement(ElementName = "KassenzettelTyp")]
        public string Type { get; set; }
    }
}
