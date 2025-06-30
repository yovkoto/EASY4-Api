namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation
{
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class Customer
    {
        public string salutation { get; set; }
        public string forename { get; set; }
        public string name { get; set; }
        public string birthDate { get; set; }

        [XmlElement(ElementName = "roleId", IsNullable = false)]
        public string roleId { get; set; }
    }
}
