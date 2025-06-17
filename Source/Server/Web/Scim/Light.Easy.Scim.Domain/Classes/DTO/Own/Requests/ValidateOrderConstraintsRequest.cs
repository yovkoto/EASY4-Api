namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Requests
{
    using System.Xml.Serialization;
    using System;

    [Serializable]
    [XmlRoot(ElementName = "product-and-location")]
    public class ValidateOrderConstraintsRequest : External.Requests.XML.ValidateOrderConstraintsXMLRequest
    { }
}
