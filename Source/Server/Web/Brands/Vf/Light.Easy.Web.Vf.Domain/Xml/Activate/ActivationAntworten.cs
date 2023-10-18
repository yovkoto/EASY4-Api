namespace Light.Easy.Web.Vf.Domain.Xml.Activate
{
    using System;
    using System.Xml.Serialization;

    [XmlRoot("Antworten")]
    public class ActivationAntworten
    {
        [XmlElement("CallYaRegistrierung")]
        public CallYaRegistrierungAntworten CallYaRegistrierung { get; set; }
    }

    public class CallYaRegistrierungAntworten
    {
        [XmlElement("AuftragsId")]
        public AuftragsId AuftragsId { get; set; }

        [XmlElement("Antwortstatus")]
        public Antwortstatus Antwortstatus { get; set; }

        [XmlElement("VOId")]
        public int VOId { get; set; }

        [XmlElement("VerkaeuferName")]
        public string VerkaeuferName { get; set; }

        [XmlElement("Privatkunde")]
        public Privatkunde Privatkunde { get; set; }

        [XmlElement("Genehmiger")]
        public string Genehmiger { get; set; }

        [XmlElement("Tarif")]
        public string Tarif { get; set; }

        [XmlElement("Kaufdatum")]
        public DateTime Kaufdatum { get; set; }

        [XmlElement("VFRufnummer")]
        public VFRufnummer VFRufnummer { get; set; }

        [XmlElement("Kennwort")]
        public string Kennwort { get; set; }

        [XmlElement("VerkaeuferTelefon")]
        public VerkaeuferTelefon VerkaeuferTelefon { get; set; }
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
        [XmlElement("Auftragsfehler")]
        public Auftragsfehler Auftragsfehler { get; set; }
    }

    public class Auftragsfehler
    {
        [XmlElement("Fehlertext")]
        public string Fehlertext { get; set; }
    }

    public class Privatkunde
    {
        [XmlElement("Anrede")]
        public string Anrede { get; set; }

        [XmlElement("Vorname")]
        public string Vorname { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("Geburtsdatum")]
        public DateTime Geburtsdatum { get; set; }

        [XmlElement("AusweisArt")]
        public string AusweisArt { get; set; }

        [XmlElement("Ausweisnummer")]
        public string Ausweisnummer { get; set; }

        [XmlElement("Identifizierungs_methode")]
        public string Identifizierungs_methode { get; set; }

        [XmlElement("AusweisGueltigesDatum")]
        public DateTime AusweisGueltigesDatum { get; set; }

        [XmlElement("AusweisAusgabeDatum")]
        public DateTime AusweisAusgabeDatum { get; set; }

        [XmlElement("AusweisAusgabeBehoerde")]
        public string AusweisAusgabeBehoerde { get; set; }

        [XmlElement("IdentifikationDoppelpruefindikator")]
        public string IdentifikationDoppelpruefindikator { get; set; }

        [XmlElement("Strasse")]
        public string Strasse { get; set; }

        [XmlElement("Hausnummer")]
        public string Hausnummer { get; set; }

        [XmlElement("Land")]
        public string Land { get; set; }

        [XmlElement("Postleitzahl")]
        public string Postleitzahl { get; set; }

        [XmlElement("Ort")]
        public string Ort { get; set; }

        [XmlElement("Ansprechpartner")]
        public string Ansprechpartner { get; set; }

        [XmlElement("EmailAdresse")]
        public string EmailAdresse { get; set; }
    }

    public class VFRufnummer
    {
        [XmlElement("NDC")]
        public string NDC { get; set; }

        [XmlElement("MSISDN")]
        public string MSISDN { get; set; }
    }

    public class VerkaeuferTelefon
    {
        [XmlElement("TelefonLandesVorwahl")]
        public string TelefonLandesVorwahl { get; set; }

        [XmlElement("TelefonVorwahl")]
        public string TelefonVorwahl { get; set; }

        [XmlElement("Telefonnummer")]
        public string Telefonnummer { get; set; }
    }

}
