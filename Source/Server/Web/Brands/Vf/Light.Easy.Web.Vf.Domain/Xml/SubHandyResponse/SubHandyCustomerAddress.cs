namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using System;

    [Serializable()]
    public class SubHandyCustomerAddress
    {
        public string Anrede { get; set; }
        public string Vorname { get; set; }
        public string Name { get; set; }
        public string Name1 { get; set; }
        public string Name2 { get; set; }
        public string Name3 { get; set; }
        public string Strasse { get; set; }
        public string Hausnummer { get; set; }
        public string Land { get; set; }
        public string Postleitzahl { get; set; }
        public string PLZ { get; set; }
        public string Ort { get; set; }
        public string Stadt { get; set; }
        public string EmailAdresse { get; set; }
    }
}
