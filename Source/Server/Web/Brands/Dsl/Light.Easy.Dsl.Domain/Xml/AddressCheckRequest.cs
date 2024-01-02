namespace Light.Easy.Dsl.Domain.Xml
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot(ElementName = "requests")]
    // [ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_ASYNC_ADDRESS_CHECK_REQ_2011_001.xsd\"")]
    public class AddressCheckRequest
    {
        public AddressCheck addressCheck { get; set; }
    }

    [Serializable]
    public class AddressCheck
    {
        public string orderId { get; set; }

        public string voId { get; set; }

        [XmlArray("addresses")]
        [XmlArrayItem("address")]
        public List<AddressForCheck> addresses { get; set; }
    }

    [Serializable]
    public class AddressForCheck
    {
        [XmlElement(Order = 1)]
        public string postcode { get; set; }

        [XmlElement(Order = 2)]
        public string city { get; set; }

        [XmlElement(Order = 3)]
        public string street { get; set; }

        [XmlElement(Order = 4)]
        public string housenumber { get; set; }

        [XmlElement(Order = 5)]
        public string district { get; set; }

        [XmlElement(Order = 6)]
        public string country { get; set; }
    }
}
