namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyUndOderKundendaten
{
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class SubHandyUndOderKundendaten
    {
        public string AuftragsId { get; set; }

        [XmlElement(ElementName = "Antwortstatus")]
        public AnswerStatus Status { get; set; }

        public string VOId { get; set; }

        public string VerkaeuferName { get; set; }

        public string Produkttyp { get; set; } = "GSM";

        [XmlElement("VFRufnummer")]
        public MobileNumber mobileNumber { get; set; }

        public string Kennwort { get; set; }

        public AbfrageWunsch AbfrageWunsch { get; set; }

        public string BEWTelefonischeBeratung { get; set; }

        public string BEWBestandsUndVerbindungsDaten { get; set; }
    }
}
