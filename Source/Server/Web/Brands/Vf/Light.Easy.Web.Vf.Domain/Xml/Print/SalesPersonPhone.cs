namespace Light.Easy.Web.Vf.Domain.Xml.Print
{
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class SalesPersonPhone
    {
        [XmlElement(ElementName = "TelefonLandesVorwahl")]
        public string AreaCodeLandLine { get; set; }

        [XmlElement(ElementName = "TelefonVorwahl")]
        public string AreaCodeMobile { get; set; }

        [XmlElement(ElementName = "Telefonnummer")]
        public string Number { get; set; }
    }
}
