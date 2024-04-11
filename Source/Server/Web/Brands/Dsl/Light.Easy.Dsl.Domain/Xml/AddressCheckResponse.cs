namespace Light.Easy.Dsl.Domain.Xml
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot(ElementName = "responses")]
    public class AddressCheckResponse
    {
        public AddressCheckData addressCheck { get; set; }
    }

    [Serializable]
    public class AddressCheckData
    {
        public AddressCheckOrder orderId { get; set; }

        public AddressCheckResponseStatus responseStatus { get; set; }

        public string voId { get; set; }

        [XmlArray("addressCheckResults")]
        [XmlArrayItem("addressCheckResult")]
        public List<AddressCheckResult> addressCheckResults { get; set; }
    }

    [Serializable]
    public class AddressCheckResponseStatus
    {
        public AddressCheckConfirmation confirmation { get; set; }
    }

    [Serializable]
    public class AddressCheckConfirmation
    {
    }

    [Serializable]
    public class AddressCheckOrder
    {
        [XmlAttribute]
        public string responseId { get; set; }

        [XmlText]
        public string text { get; set; }
    }

    [Serializable]
    public class AddressCheckResult
    {
        public AddressForCheck originalAddress { get; set; }

        public AddressForCheck fuzzyPostAddress { get; set; }
    }
}
