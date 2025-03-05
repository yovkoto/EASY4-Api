namespace Light.Easy.Fibre.Domain.Classes.DTO.Own.Requests
{
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot(ElementName = "product-and-location")]
    public class ValidateOrderRequest : External.Requests.XML.ValidateOrderXML
    {
        public string Void { get; set; }
    }
}
