namespace Light.Easy.Web.Vf.Domain.Xml.Print
{
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using System;
    using System.Xml.Serialization;

    [Serializable]
    public class ActivationCallYa
    {
        [XmlElement(ElementName = "AuftragsId")]
        public string ContractId { get; set; }

        [XmlElement(ElementName = "Antwortstatus")]
        public AnswerStatus Status { get; set; }

        [XmlElement(ElementName = "VOId")]
        public string Void { get; set; }

        [XmlElement(ElementName = "VerkaeuferName")]
        public string EmployeeName { get; set; }

        [XmlElement(ElementName = "Privatkunde")]
        public PrivateCustomerCallYa Private { get; set; }

        [XmlElement(ElementName = "Genehmiger")]
        public string Approver { get; set; }

        [XmlElement("Tarif")]
        public string Tariff { get; set; }

        [XmlElement(ElementName = "Kundennummer")]
        public string CustomerId { get; set; }

        [XmlElement("Kaufdatum")]
        public string DateOfPurchase { get; set; }

        [XmlElement("VFRufnummer")]
        public MobileNumber mobileNumber { get; set; }

        [XmlElement(ElementName = "Kennwort")]
        public string Password { get; set; }

        [XmlElement("Bankverbindung")]
        public Payment Payment { get; set; }

        [XmlElement("VerkaeuferTelefon")]
        public SalesPersonPhone SalesPersonPhone { get; set; }

        [XmlElement("Bemerkungen")]
        public string Remarks { get; set; } // v.g. this will hold the callya activation info

        public AnswerInfo GetInfo() => new AnswerInfo()
        {
            ContractId = this.ContractId,
            CustomerId = this.CustomerId,
            // Sim = this.Participants[0].GSM.Sim.SIMSerialNumber,
            MobileNumber = this.mobileNumber.NDC + this.mobileNumber.MSISDN,
            Text = this.Remarks == null ? "" : "Die CallYa Karte wurde erfolgreich aktiviert.",
            Info = this.Remarks == null ? "" : "Die CallYa Karte wurde erfolgreich aktiviert."
        };
    }

}
