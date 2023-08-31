namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors
{
    using System.Xml.Serialization;

    [XmlRoot("Antworten")]
    public class AntwortenForSubError
    {
        [XmlElement("SubHandyUndOderKundendaten")]
        public SubHandyUndOderKundendaten SubHandyUndOderKundendaten { get; set; }
    }

    public class SubHandyUndOderKundendaten
    {
        [XmlElement("AuftragsId")]
        public string AuftragsId { get; set; }

        [XmlElement("Antwortstatus")]
        public Antwortstatus Antwortstatus { get; set; }

        [XmlElement("VOId")]
        public string VOId { get; set; }

        [XmlElement("VerkaeuferName")]
        public string VerkaeuferName { get; set; }

        [XmlElement("Produkttyp")]
        public string Produkttyp { get; set; }

        [XmlElement("VFRufnummer")]
        public VFRufnummer VFRufnummer { get; set; }

        [XmlElement("Kennwort")]
        public string Kennwort { get; set; }

        [XmlElement("AbfrageWunsch")]
        public AbfrageWunsch AbfrageWunsch { get; set; }
    }

    public class Antwortstatus
    {
        [XmlElement("Fehler")]
        public Fehler Fehler { get; set; }
    }

    public class Fehler
    {
        [XmlElement("Fehlernummer")]
        public string Fehlernummer { get; set; }

        [XmlElement("Fehlertext")]
        public string Fehlertext { get; set; }
    }

    public class VFRufnummer
    {
        [XmlElement("NDC")]
        public string NDC { get; set; }

        [XmlElement("MSISDN")]
        public string MSISDN { get; set; }
    }

    public class AbfrageWunsch
    {
        [XmlElement("Kundendaten")]
        public string Kundendaten { get; set; }

        [XmlElement("Subhandydaten")]
        public string Subhandydaten { get; set; }

        [XmlElement("PartnerkarteUndZusatzdaten")]
        public string PartnerkarteUndZusatzdaten { get; set; }

        [XmlElement("Tarifliste")]
        public string Tarifliste { get; set; }
    }

}
