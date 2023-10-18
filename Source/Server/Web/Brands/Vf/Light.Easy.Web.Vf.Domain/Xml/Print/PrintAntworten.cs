namespace Light.Easy.Web.Vf.Domain.Xml.Print
{
    using System;
    using System.Xml.Serialization;

    [XmlRoot("Antworten")]
    public class PrintAntworten
    {
        [XmlElement("Druck")]
        public DruckAntworten Druck { get; set; }
    }

    public class DruckAntworten
    {
        [XmlElement("AuftragsId")]
        public AuftragsId AuftragsId { get; set; }

        [XmlElement("BatchId")]
        public int BatchId { get; set; }

        [XmlElement("Antwortstatus")]
        public Antwortstatus Antwortstatus { get; set; }

        [XmlElement("VOId")]
        public int VOId { get; set; }
    }

    public class AuftragsId
    {
        [XmlAttribute("ResponseId")]
        public string ResponseId { get; set; }

        [XmlText]
        public string Value { get; set; }
    }

    public class Antwortstatus
    {
        [XmlElement("Bestaetigung")]
        public string Bestaetigung { get; set; }
    }

}
