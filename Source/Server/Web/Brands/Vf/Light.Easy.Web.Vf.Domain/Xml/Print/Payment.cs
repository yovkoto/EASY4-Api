namespace Light.Easy.Web.Vf.Domain.Xml.Print
{
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class Payment
    {
        public string IBAN { get; set; }

        public string BIC { get; set; }

        [XmlElement(ElementName = "Kontoinhaber")]
        public string Owner { get; set; }

        [XmlElement(ElementName = "Verwendungszweck", IsNullable = false)]
        public string Usage { get; set; } = "Vodafone Rechnung";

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
        public string ContactPerson { get; set; }

        public static Payment CreateEmptyInstance()
        {
            Payment payment = new Payment();
            payment.Usage = payment.Country = null;
            return payment;
        }

        [XmlElement(ElementName = "EmailAdresse", IsNullable = false)]
        public string Email { get; set; }
    }
}
