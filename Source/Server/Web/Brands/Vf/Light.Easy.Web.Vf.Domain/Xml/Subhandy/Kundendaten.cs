namespace Light.Easy.Web.Vf.Domain.Xml.Subhandy
{
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class Kundendaten
    {
        [XmlElement("Rufnummer")]
        public MobileNumber mobileNumber { get; set; }

        public string BEWBestandsUndVerbindungsDaten { get; set; }

        public string BEWTelefonischeBeratung { get; set; }

        [XmlIgnore]
        public bool? WaiveCS { get; set; }

        [XmlIgnore]
        public bool? Waive24MonthMaxContractLimit { get; set; }
    }
}
