namespace Light.Easy.Web.Vf.Domain.Xml.Print
{
    using System;
    using System.Xml.Serialization;

    [XmlRoot("Auftraege")]
    public class PrintAuftraege
    {
        [XmlElement("BatchId")]
        public int BatchId { get; set; }

        [XmlElement("CallYaRegistrierung")]
        public CallYaRegistrierung CallYaRegistrierung { get; set; }
    }

    public class CallYaRegistrierung
    {
        [XmlElement("Druck")]
        public DruckAuftraege Druck { get; set; }

        [XmlElement("AuftragsId")]
        public string AuftragsId { get; set; }

        [XmlElement("VOId")]
        public int VOId { get; set; }

        [XmlElement("VerkaeuferName")]
        public string VerkaeuferName { get; set; }

        [XmlElement("Privatkunde")]
        public Privatkunde Privatkunde { get; set; }

        [XmlElement("LegitimationBestaetigt")]
        public string LegitimationBestaetigt { get; set; }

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

        [XmlElement("Widerspruch")]
        public Widerspruch Widerspruch { get; set; }
    }

    public class DruckAuftraege
    {
        [XmlElement("POSAdresse")]
        public POSAdresse POSAdresse { get; set; }
    }

    public class POSAdresse
    {
        [XmlElement("Name1")]
        public string Name1 { get; set; }

        [XmlElement("Strasse")]
        public string Strasse { get; set; }

        [XmlElement("Hausnummer")]
        public string Hausnummer { get; set; }

        [XmlElement("Postleitzahl")]
        public string Postleitzahl { get; set; }

        [XmlElement("Ort")]
        public string Ort { get; set; }

        [XmlElement("Telefon")]
        public Telefon Telefon { get; set; }
    }

    public class Telefon
    {
        [XmlElement("CC")]
        public string CC { get; set; }

        [XmlElement("NDC")]
        public string NDC { get; set; }

        [XmlElement("SN")]
        public string SN { get; set; }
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

    public class Widerspruch
    {
        [XmlElement("GegenNutzungVonBestandsUndVerbindungsdaten")]
        public string GegenNutzungVonBestandsUndVerbindungsdaten { get; set; }

        [XmlElement("KeinKontaktOderBeratung")]
        public string KeinKontaktOderBeratung { get; set; }
    }

}
