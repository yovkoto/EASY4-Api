namespace Light.Easy.Web.Vf.Domain.Xml.Print
{
    using Light.Easy.Web.Vf.Domain.Xml.Subhandy;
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

    [Serializable]
    public class Confirmation { }

    [Serializable]
    public class SalesSlip
    {
        [XmlElement(ElementName = "KassenzettelTyp")]
        public string Type { get; set; }
    }

    [Serializable]
    public class FollowUp
    {
        public string Fehlertext { get; set; }
    }

    [Serializable]
    public class ValidationError
    {
        [XmlElement(ElementName = "ZumindestEinerFolgenderFehlerMussBehobenWerden")]
        public AtLeastOne AtLeastOne { get; set; }
    }


    [Serializable]
    public class BackendError
    {
        public string errorNumber { get; set; }
        public string errorText { get; set; }

        public override string ToString() => string.Format("{0} ({1})", errorText, errorNumber);
    }

    [Serializable]
    public class BackendErrorObject : BaseErrorItem { }

    [Serializable]
    public class Rot_ErwerbNichtMoeglich { }

    [Serializable]
    public class Gelb_ErwerbMoeglichMitTarifwechsel { }

    [Serializable]
    public class Gruen_ErwerbMoeglich { }
}
