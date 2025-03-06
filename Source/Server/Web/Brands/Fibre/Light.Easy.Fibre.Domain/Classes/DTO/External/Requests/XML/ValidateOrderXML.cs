namespace Light.Easy.Fibre.Domain.Classes.DTO.External.Requests.XML
{
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot(ElementName = "product-and-location")]
    public class ValidateOrderXML
    {
        [XmlElement("product")]
        public ValidatedProduct Product { get; set; }

        [XmlElement("installation")]
        public ValidatedInstallation Installation { get; set; }
    }

    [Serializable()]
    public class ValidatedProduct
    {
        [XmlElement("id")]
        public string Id { get; set; }

        [XmlElement("option")]
        public List<Option> option { get; set; }
    }

    [Serializable()]
    public class ValidatedInstallation
    {
        [XmlElement("address")]
        public Address Address { get; set; }

        //[XmlElement("previous-provider")]
        //public string Provider { get; set; }

        //[XmlElement("existing-phone-numbers", IsNullable = false)]
        //public ContactPhone PortingNumber { get; set; }
    }
}
