namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors
{
    using System.Xml.Schema;
    using System.Xml.Serialization;

    [XmlRoot("Antworten")]
    public class AntwortenForSubError
    {
        public Fehler Fehler { get; set; }
    }

    public class Fehler
    {
        public string Fehlertext { get; set; }
        public Auftraege Auftraege { get; set; }
    }

    public class Auftraege
    {
        [XmlAttribute("xsi", Namespace = XmlSchema.InstanceNamespace)]
        public string xsi { get; set; } = "http://www.w3.org/2001/XMLSchema-instance";

        [XmlAttribute("noNamespaceSchemaLocation")]
        public string noNamespaceSchemaLocation { get; set; } = "DEU_ASYNC_SUBHANDY_KUNDENDATEN_REQ_2022_002.xsd";

        public SubHandyUndOderKundendaten SubHandyUndOderKundendaten { get; set; }
    }

    public class SubHandyUndOderKundendaten
    {
        public string AuftragsId { get; set; }
        public string VOId { get; set; }
        public string VerkaeuferName { get; set; }
        public string Produkttyp { get; set; }
        public VFRufnummer VFRufnummer { get; set; }
        public string Kennwort { get; set; }
        public AbfrageWunsch AbfrageWunsch { get; set; }
    }

    public class VFRufnummer
    {
        public string NDC { get; set; }
        public string MSISDN { get; set; }
    }

    public class AbfrageWunsch
    {
        public Kundendaten Kundendaten { get; set; }
        public Subhandydaten Subhandydaten { get; set; }
        public PartnerkarteUndZusatzdaten PartnerkarteUndZusatzdaten { get; set; }
        public Tarifliste Tarifliste { get; set; }
    }

    public class Kundendaten { }
    public class Subhandydaten { }
    public class PartnerkarteUndZusatzdaten { }
    public class Tarifliste { }
}
