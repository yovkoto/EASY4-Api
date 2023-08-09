namespace Light.Easy.Web.Vf.Domain.Xml
{
    using System;
    using System.Collections.Generic;
    using System.Text;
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
