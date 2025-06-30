using Light.Easy.Web.Vf.Domain.Xml.Subhandy;

namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels
{
    using Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors;
    using System;
    using System.Xml.Serialization;

    [Serializable]
    public class AnswerStatus
    {
        [XmlElement(ElementName = "Bestaetigung")]
        public Confirmation Confirmation { get; set; }

        [XmlElement(ElementName = "confirmation")]
        public Confirmation ConfirmationEn { get; set; }

        [XmlElement(ElementName = "KassenzettelInfo")]
        public SalesSlip SalesSlip { get; set; }

        public FollowUp FollowUp { get; set; }

        public string allgemeinerHinweis { get; set; }

        [XmlElement(ElementName = "Validierungsfehler")]
        public ValidationError ValidationError { get; set; }

        /// <summary>
        /// Delivered in CustomerGroupCreate
        /// </summary>
        public BackendError backendError { get; set; }

        /// <summary>
        /// Delivered for portation
        /// </summary>
        [XmlElement(ElementName = "Backendfehler")]
        public BackendErrorObject BackendErrorInfo { get; set; } //the above property looks the same as this one but it is not- no xml mapping + different object

        [XmlElement("Auftragsfehler")]
        public ContractError ContractError { get; set; }

        /// <summary>
        /// Delivered in Callya error
        /// </summary>
        [XmlElement("MehrkartenkontrolleGescheitert")]
        public string MultiCardControlFailed { get; set; }

        /// <summary>
        /// Delivered for CallYa
        /// </summary>
        [XmlElement("Ablehnung")]
        public ContractError ContractErrorCallYa { get; set; }

        [XmlElement("Kaution")]
        public WarningClass Warning { get; set; }

        [XmlElement("AblehnungVomBisherigenDienstanbieter")]
        public RejectionFromPreviousService RejectionFromPreviousServiceProvider { get; set; }

        [XmlElement("Fehler")]
        public Error Error { get; set; }

        [XmlElement("Ablehnung-Boni")]
        public PaymentRejected PaymentRejected { get; set; }

        public InBearbeitung InBearbeitung { get; set; }

        [XmlElement("Abbruch")]
        public BreakUp BreakUp { get; set; }

        public Rot_ErwerbNichtMoeglich Rot_ErwerbNichtMoeglich { get; set; }

        public Gelb_ErwerbMoeglichMitTarifwechsel Gelb_ErwerbMoeglichMitTarifwechsel { get; set; }

        public Gruen_ErwerbMoeglich Gruen_ErwerbMoeglich { get; set; }

        public string GetFollowup() => this.FollowUp.Fehlertext;
    }
}
