namespace Light.Easy.Tivano.Domain.XMLrequests
{
    using System;
    using System.Collections.Generic;
    using System.Text;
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
