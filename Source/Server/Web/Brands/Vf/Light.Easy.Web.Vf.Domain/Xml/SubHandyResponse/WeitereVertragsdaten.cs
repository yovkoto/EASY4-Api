namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Domain.Common.Extensions;
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class weitereVertragsdaten
    {
        public string Rahmenvertrag { get; set; }
        public Rechnungsmedium Rechnungsmedium { get; set; }

        public string Vertragsbeginn { get; set; }

        public string Laufzeit { get; set; }

        public string Vertragsende { get; set; }

        public string Aktivierung { get; set; }

        public int Kartenanzahl { get; set; }

        [XmlIgnore]
        public DateTime? VertragsbeginnnDate => string.IsNullOrEmpty(this.Vertragsbeginn) || !this.Vertragsbeginn.IsDate() ? null : (DateTime?)DateTime.Parse(this.Vertragsbeginn);

        [XmlIgnore]
        public DateTime? VertragsendeDate => string.IsNullOrEmpty(this.Vertragsende) || !this.Vertragsende.IsDate() ? null : (DateTime?)DateTime.Parse(this.Vertragsende);

        [XmlIgnore]
        public DateTime? AktivierungDate => string.IsNullOrEmpty(this.Aktivierung) || !this.Aktivierung.IsDate() ? null : (DateTime?)DateTime.Parse(this.Aktivierung);
    }
}
