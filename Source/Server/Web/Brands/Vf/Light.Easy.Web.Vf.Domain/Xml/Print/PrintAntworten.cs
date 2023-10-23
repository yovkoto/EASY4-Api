namespace Light.Easy.Web.Vf.Domain.Xml.Print
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using System;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot("Druck")]
    public class ActivationVfPrintC : ContractPrintAnswerInner { }

    [Serializable]
    [XmlRoot("Antworten")]
    public class ResponseVfPrintC
    {
        [XmlElement("Druck")]
        public ActivationVfPrintC Druck { get; set; }
    }

    [Serializable, XmlRoot("Druck")]
    public class ContractPrintAnswerInner
    {
        [XmlElement(ElementName = "AuftragsId")]
        public ContractId Contract { get; set; }

        public string BatchId { get; set; }

        [XmlElement(ElementName = "Antwortstatus")]
        public AnswerStatus Status { get; set; }

        [XmlElement(ElementName = "VOId")]
        public string VOId { get; set; }

        public AnswerInfo GetInfo() => new AnswerInfo()
        {
            ResponseId = this.Contract.ResponseId,
            Binary = this.Contract.Text + ".pdf"
        };
    }

}
