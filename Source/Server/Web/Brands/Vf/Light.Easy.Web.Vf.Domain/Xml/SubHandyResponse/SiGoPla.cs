namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Domain.Common.Extensions;
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class SiGoPla
    {
        public string AktuellerStatus { get; set; }
        public string Statusbeginn { get; set; }
        public string Statusende { get; set; }
        public string Statuswert { get; set; }
        public string ErrechneterStatus { get; set; }

        [XmlIgnore]
        public DateTime? StatusbeginnDate => string.IsNullOrEmpty(this.Statusbeginn) || !this.Statusbeginn.IsDate() ? null : (DateTime?)DateTime.Parse(this.Statusbeginn);

        [XmlIgnore]
        public DateTime? StatusendeDate => string.IsNullOrEmpty(this.Statusende) || !this.Statusende.IsDate() ? null : (DateTime?)DateTime.Parse(this.Statusende);
    }
}
