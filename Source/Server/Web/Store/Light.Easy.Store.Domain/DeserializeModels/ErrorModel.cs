namespace Light.Easy.Store.Domain.DeserializeModels
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Telefon")]
    public class TelefonError
    {
        public int CC { get; set; }

        public int NDC { get; set; }

        public int SN { get; set; }
    }

    [XmlRoot(ElementName = "POSAdresse")]
    public class POSAdresseError
    {
        public string Name1 { get; set; }

        public string Strasse { get; set; }

        public int Hausnummer { get; set; }

        public int Postleitzahl { get; set; }

        public string Ort { get; set; }

        public TelefonError Telefon { get; set; }
    }

    [XmlRoot(ElementName = "Druck")]
    public class DruckError
    {
        public POSAdresseError POSAdresse { get; set; }
    }

    [XmlRoot(ElementName = "Bankverbindung")]
    public class BankverbindungError
    {
        public string IBAN { get; set; }

        public string Kontoinhaber { get; set; }

        public string Verwendungszweck { get; set; }

        public string Strasse { get; set; }

        public int Hausnummer { get; set; }

        public string Land { get; set; }

        public int Postleitzahl { get; set; }

        public string Ort { get; set; }
    }

    [XmlRoot(ElementName = "Rechnungsmedium")]
    public class RechnungsmediumError
    {
        public string Art { get; set; }
    }

    [XmlRoot(ElementName = "Rechnung")]
    public class RechnungError
    {
        public RechnungsmediumError Rechnungsmedium { get; set; }
    }

    [XmlRoot(ElementName = "Privatkunde")]
    public class PrivatkundeError
    {
        public string Anrede { get; set; }

        public string Vorname { get; set; }

        public string Name { get; set; }

        public string Strasse { get; set; }

        public int Hausnummer { get; set; }

        public string Ort { get; set; }

        public string Land { get; set; }

        public int Postleitzahl { get; set; }

        public string Ansprechpartner { get; set; }

        public string EmailAdresse { get; set; }

        public DateTime Geburtsdatum { get; set; }

        public int Personalausweisnummer { get; set; }

        public BankverbindungError Bankverbindung { get; set; }

        public RechnungError Rechnung { get; set; }
    }

    [XmlRoot(ElementName = "Widerspruch")]
    public class WiderspruchError
    {
        public bool BEWBestandsUndVerbindungsdaten { get; set; }

        public bool BEWTelefonischeBeratung { get; set; }
    }

    public class Kundendaten
    {
        public PrivatkundeError Privatkunde { get; set; }

        public string Zusatzauftrag { get; set; }

        public string Kennwort { get; set; }

        public WiderspruchError Widerspruch { get; set; }

        public DateTime Erfassungsdatum { get; set; }
    }

    public class IMEI
    {
        public object nachtraeglicheErfassung { get; set; }
    }

    public class Simkarte
    {
        public double VFSIMSeriennummer { get; set; }

        public IMEI IMEI { get; set; }
    }

    [XmlRoot(ElementName = "Zusatzdienst")]
    public class ZusatzdienstError
    {
        public string Name { get; set; }
    }

    [XmlRoot(ElementName = "Dienste")]
    public class DiensteError
    {
        public List<ZusatzdienstError> Zusatzdienst { get; set; }

        public string Mailbox { get; set; }

        public string RufnummernAnzeige { get; set; }
    }

    public class GSM
    {
        public int TeilnehmerID { get; set; }

        public Simkarte Simkarte { get; set; }

        public DateTime Vertragsbeginn { get; set; }

        public string Tarif { get; set; }

        public DiensteError Dienste { get; set; }

        public string Verbindungsuebersicht { get; set; }

        public string Zielrufnummerndarstellung { get; set; }

        public string Kostenstelle { get; set; }
    }

    public class Teilnehmer
    {
        public GSM GSM { get; set; }
    }

    public class Produkte
    {
        public Teilnehmer Teilnehmer { get; set; }
    }

    public class Aktivierung
    {
        public DruckError Druck { get; set; }

        public string AuftragsId { get; set; }

        public int VOId { get; set; }

        public string VerkaeuferName { get; set; }

        public Kundendaten Kundendaten { get; set; }

        public Produkte Produkte { get; set; }
    }

    [XmlRoot(ElementName = "Auftraege")]
    public class Assignments
    {
        public int BatchId { get; set; }

        public Aktivierung Aktivierung { get; set; }

        public string xsi { get; set; }

        public string noNamespaceSchemaLocation { get; set; }

        public string text { get; set; }
    }
}