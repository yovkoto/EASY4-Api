namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy
{
    using System;
    using System.Xml.Serialization;

    [Serializable]
    public class Base
    {
        public string BatchId { get; set; }
    }

    [Serializable]
    [XmlRoot(ElementName = "Antworten")]
    public class BaseAnswer { }

    [Serializable]
    [XmlRoot(ElementName = "Fehler")]
    public class BaseError
    {
        [XmlElement(ElementName = "Fehlertext")]
        public string Text { get; set; }
    }

    [Serializable]
    public class FollowUp
    {
        public string Fehlertext { get; set; }
    }


    [Serializable]
    public class Confirmation { }

    [Serializable, XmlRoot("Auftragsfehler")]
    public class ContractError
    {
        [XmlElement("Fehlertext")]
        public string Text { get; set; }
    }
}
