namespace Light.Easy.Web.Vf.Domain.Xml.Print
{
    using System;
    using System.Xml.Serialization;

    [Serializable]
    public class ContractId
    {
        [XmlAttribute]
        public string ResponseId { get; set; }

        [XmlText]
        public string Text { get; set; }
    }
}
