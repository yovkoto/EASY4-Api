namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.Antwortstatus
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using Light.Easy.Web.Vf.Domain.Xml.Subhandy;
    using Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse;
    using System;
    using System.Xml.Serialization;

    [Serializable]
    public class Antwortstatus
    {
        public Gruen_ErwerbMoeglich Gruen_ErwerbMoeglich { get; set; }
        public Gelb_ErwerbMoeglichMitTarifwechsel Gelb_ErwerbMoeglichMitTarifwechsel { get; set; }
        public Rot_ErwerbNichtMoeglich Rot_ErwerbNichtMoeglich { get; set; }
        public ErwerbMitAddedRuntimeMoeglich ErwerbMitAddedRuntimeMoeglich { get; set; }
        public VertragsverlaengerungDurchgefuehrt VertragsverlaengerungDurchgefuehrt { get; set; }
        public VertragsverlaengerungNichtDurchgefuehrt VertragsverlaengerungNichtDurchgefuehrt { get; set; }
        public VertragsverlaengerungDurchgefuehrtDiensteAendernNichtDurchgefuehrt VertragsverlaengerungDurchgefuehrtDiensteAendernNichtDurchgefuehrt { get; set; }

        [XmlElement("Hinweis")]
        public string Hint { get; set; }

        [XmlElement("Auftragsfehler")]
        public ContractError ContractError { get; set; }

        public FollowUp FollowUp { get; set; }

        [XmlElement(ElementName = "Validierungsfehler")]
        public ValidationError ValidationError { get; set; }

        [XmlElement("Fehler")]
        public Error Error { get; set; }

        [XmlElement(ElementName = "Backendfehler")]
        public BackendErrorObject BackendErrorInfo { get; set; }
    }
}
