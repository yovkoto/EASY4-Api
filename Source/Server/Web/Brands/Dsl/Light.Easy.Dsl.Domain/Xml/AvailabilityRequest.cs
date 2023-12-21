namespace Light.Easy.Dsl.Domain.Xml
{
    using System;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot(ElementName = "requests")]
    // [ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_ASYNC_DSL_AVAILABILITY_REQ_2011_001.xsd\"")]
    public class AvailabilityRequest
    {
        public Availability dslAvailability { get; set; }
    }
}
