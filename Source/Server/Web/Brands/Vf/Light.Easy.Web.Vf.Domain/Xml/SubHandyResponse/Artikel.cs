namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System;

    [Serializable]
    public class Artikel
    {
        public string Artikelnummer { get; set; }
        public string Artikelbeschreibung { get; set; }
        public ArtikelPreis Preis { get; set; }
    }
}
