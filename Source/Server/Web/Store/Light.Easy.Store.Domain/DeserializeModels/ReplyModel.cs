namespace Light.Easy.Store.Domain.DeserializeModels
{
    using System;

    public class Telefon
    {
        public int CC { get; set; }

        public int NDC { get; set; }

        public int SN { get; set; }
    }

    public class POSAdresse
    {
        public string Name1 { get; set; }

        public string Strasse { get; set; }

        public int Hausnummer { get; set; }

        public int Postleitzahl { get; set; }

        public string Ort { get; set; }

        public Telefon Telefon { get; set; }
    }

    public class Druck
    {
        public POSAdresse POSAdresse { get; set; }

        public string Kuendigung { get; set; }
    }

    public class Bankverbindung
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

    public class Rechnungsmedium
    {
        public string Art { get; set; }
    }

    public class Rechnung
    {
        public Rechnungsmedium Rechnungsmedium { get; set; }
    }

    public class Privatkunde
    {
        public string Anrede { get; set; }

        public string Vorname { get; set; }

        public string Name { get; set; }

        public string Strasse { get; set; }

        public int Hausnummer { get; set; }

        public string Ort { get; set; }

        public string Land { get; set; }

        public int Postleitzahl { get; set; }

        public int Landesvorwahl { get; set; }

        public int Vorwahl { get; set; }

        public int Telefonnummer { get; set; }

        public string Ansprechpartner { get; set; }

        public string EmailAdresse { get; set; }

        public DateTime Geburtsdatum { get; set; }

        public int Personalausweisnummer { get; set; }

        public Bankverbindung Bankverbindung { get; set; }

        public Rechnung Rechnung { get; set; }
    }

    public class Zusatzdienst
    {
        public string Name { get; set; }
    }

    public class Dienste
    {
        public Zusatzdienst Zusatzdienst { get; set; }

        public string Mailbox { get; set; }

        public string RufnummernAnzeige { get; set; }
    }

    public class Privat
    {
        public string Vorname { get; set; }

        public string Name { get; set; }

        public DateTime Geburtsdatum { get; set; }
    }

    public class KundendatenBeimBisherigenDienstanbieter
    {
        public Privat Privat { get; set; }
    }

    public class Vertragsinfo
    {
        public string BisherigerDienstanbieter { get; set; }

        public int KundennummerBeimBisherigenDienstanbieter { get; set; }

        public DateTime KuendigungsdatumBeimBisherigenDienstanbieter { get; set; }

        public string GewuenschterKartentyp { get; set; }

        public KundendatenBeimBisherigenDienstanbieter KundendatenBeimBisherigenDienstanbieter { get; set; }
    }

    public class Rufnummer
    {
        public int NDC { get; set; }

        public int MSISDN { get; set; }
    }

    public class Rufnummern
    {
        public Vertragsinfo Vertragsinfo { get; set; }

        public Rufnummer Rufnummer { get; set; }

        public object Schnellstmoeglich { get; set; }

        public object VertragsEnde { get; set; }
    }

    public class Widerspruch
    {
        public bool BEWBestandsUndVerbindungsdaten { get; set; }

        public bool BEWTelefonischeBeratung { get; set; }
    }

    public class Portierung
    {
        public Druck Druck { get; set; }

        public string AuftragsId { get; set; }

        public int VOId { get; set; }

        public string VerkaeuferName { get; set; }

        public Privatkunde Privatkunde { get; set; }

        public string Zusatzauftrag { get; set; }

        public string Kennwort { get; set; }

        public Dienste Dienste { get; set; }

        public Rufnummern Rufnummern { get; set; }

        public string Tarif { get; set; }

        public string Verbindungsuebersicht { get; set; }

        public string Zielrufnummerndarstellung { get; set; }

        public Widerspruch Widerspruch { get; set; }

        public DateTime Erfassungsdatum { get; set; }
    }

    public class Auftraege
    {
        public int BatchId { get; set; }

        public Portierung Portierung { get; set; }

        public string xsi { get; set; }

        public string noNamespaceSchemaLocation { get; set; }

        public string text { get; set; }
    }

    public class Fehler
    {
        public string Fehlertext { get; set; }

        public Auftraege Auftraege { get; set; }
    }

    public class Antworten
    {
        public Fehler Fehler { get; set; }
    }
}