namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Domain.Common.Extensions;
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class SubHandyCustomerData
    {
        public string Kundennummer { get; set; }

        public SubHandyCustomerAddress Kundenadresse { get; set; }

        public string VodafoneStarsRegistriert { get; set; }

        public string Kontotyp { get; set; }

        public string Handelsregisternummer { get; set; }

        public string Geburtsdatum { get; set; }

        public string MkEkIndikator { get; set; }

        [XmlIgnore]
        public DateTime? Birthday => string.IsNullOrEmpty(this.Geburtsdatum) || !this.Geburtsdatum.IsDate() ? null : (DateTime?)DateTime.Parse(this.Geburtsdatum);
    }
}
