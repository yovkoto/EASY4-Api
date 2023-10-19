namespace Light.Easy.Web.Vf.Domain.Xml.Print
{
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class PrivateCustomerCallYa
    {
        [XmlElement(ElementName = "Anrede")]
        public string Salutation { get; set; }

        [XmlElement(ElementName = "Vorname")]
        public string Firstname { get; set; }

        [XmlElement(ElementName = "Name")]
        public string Surname { get; set; }

        [XmlElement(ElementName = "Geburtsdatum")]
        public string Birthday { get; set; }

        [XmlElement(ElementName = "AusweisArt")]
        public string IDcardType { get; set; }

        [XmlElement(ElementName = "Ausweisnummer")]
        public string IDcardNumber { get; set; }

        [XmlElement(ElementName = "Identifizierungs_methode")]
        public string IdentificationMethod { get; set; } = "POS";

        [XmlElement(ElementName = "AusweisGueltigesDatum")]
        public string IDcardValidDate { get; set; }

        [XmlElement(ElementName = "AusweisAusgabeDatum")]
        public string IDcardIssuedDate { get; set; }

        [XmlElement(ElementName = "AusweisAusgabeBehoerde")]
        public string IDcardAuthority { get; set; }

        [XmlElement(ElementName = "eATnummer", IsNullable = false)]
        public string NonGermanIdATnumber { get; set; }

        [XmlElement(ElementName = "eATGueltigesDatum")]
        public string IdCardATDate { get; set; }

        [XmlElement(ElementName = "Strasse")]
        public string Street { get; set; }

        [XmlElement(ElementName = "Hausnummer")]
        public string Number { get; set; }

        [XmlElement(ElementName = "Land")]
        public string Country { get; set; } = "D";

        [XmlElement(ElementName = "Postleitzahl")]
        public string ZIP { get; set; }

        [XmlElement(ElementName = "Ort")]
        public string City { get; set; }

        [XmlElement(ElementName = "Ansprechpartner")]
        public new string ContactPerson { get; set; }

        [XmlElement(ElementName = "EmailAdresse")]
        public string EMail { get; set; }

        [XmlElement(ElementName = "Landesvorwahl", IsNullable = false)]
        public string LandCode { get; set; }

        [XmlElement(ElementName = "Vorwahl", IsNullable = false)]
        public string TelPrefix { get; set; }

        [XmlElement(ElementName = "Telefonnummer", IsNullable = false)]
        public string TelNumber { get; set; }
    }
}
