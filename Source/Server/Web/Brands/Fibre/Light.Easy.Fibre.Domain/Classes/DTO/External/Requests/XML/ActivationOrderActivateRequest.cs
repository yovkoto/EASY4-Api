namespace Light.Easy.Fibre.Domain.Classes.DTO.External.Requests.XML
{
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    [XmlRoot(ElementName = "order-status-input")]
    public class ActivationOrderActivateRequest
    {
        [XmlElement("status")]
        public string Status { get; set; }

        public static ActivationOrderActivateRequest mapOrderToXML()
        {
            ActivationOrderActivateRequest xml = new ActivationOrderActivateRequest();
            xml.Status = "CLEARED";
            return xml;
        }
    }
}
