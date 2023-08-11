namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Domain.Common.Extensions;
    using System.Xml.Serialization;
    using System;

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
        public DateTime? VertragsbeginnnDate => string.IsNullOrEmpty(Vertragsbeginn) || !Vertragsbeginn.IsDate() ? null : (DateTime?)DateTime.Parse(Vertragsbeginn);

        [XmlIgnore]
        public DateTime? VertragsendeDate => string.IsNullOrEmpty(Vertragsende) || !Vertragsende.IsDate() ? null : (DateTime?)DateTime.Parse(Vertragsende);

        [XmlIgnore]
        public DateTime? AktivierungDate => string.IsNullOrEmpty(Aktivierung) || !Aktivierung.IsDate() ? null : (DateTime?)DateTime.Parse(Aktivierung);
    }
}
