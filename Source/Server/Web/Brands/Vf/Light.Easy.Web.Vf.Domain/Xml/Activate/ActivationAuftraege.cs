namespace Light.Easy.Web.Vf.Domain.Xml.Activate
{
    using System.Xml.Serialization;

    [XmlRoot("Auftraege", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
    public class ActivationAuftraege
    {
        [XmlElement("CallYaRegistrierung")]
        public CallYaRegistrierungAuftraege CallYaRegistrierung { get; set; }
    }

    public class CallYaRegistrierungAuftraege
    {
        [XmlElement("VOId")]
        public int VOId { get; set; }

        [XmlElement("AuftragsId")]
        public string AuftragsId { get; set; }

        [XmlElement("AusdruckReferenzID")]
        public string AusdruckReferenzID { get; set; }
    }

}
