namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Requests
{
    using System;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot(ElementName = "product-and-location")]
    public class ValidateOrderConstraintsRequest : External.Requests.XML.ValidateOrderConstraintsXMLRequest
    { }
}
