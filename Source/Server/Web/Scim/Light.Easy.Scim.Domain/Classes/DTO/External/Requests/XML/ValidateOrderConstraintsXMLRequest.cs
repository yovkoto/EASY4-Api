namespace Light.Easy.Scim.Domain.Classes.DTO.External.Requests.XML
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using System;

    [Serializable]
    [XmlRoot(ElementName = "product-and-location")]
    public class ValidateOrderConstraintsXMLRequest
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

        [XmlElement("previous-provider", IsNullable = true)]
        public string PreviousProvider { get; set; }

        [XmlElement("ownership-status", IsNullable = true)]
        public string OwnershipStatus { get; set; }


        [XmlElement("existing-phone-numbers", IsNullable = true)]
        public List<ValidatedPhoneNumber> ExistingPhoneNumbers { get; set; }
    }

    [Serializable()]    
    public class ValidatedPhoneNumber
    {
        [XmlElement("number")]
        public string Number { get; set; }
    }
}
