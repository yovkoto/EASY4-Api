namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation
{
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class ContactMedium
    {
        public string contactName { get; set; }

        public FixedNetPhoneNumber fixedNetPhoneNumber { get; set; }

        public MobilePhoneNumber mobilePhoneNumber { get; set; }

        public string emailAddress { get; set; }

        [XmlElement(ElementName = "serialNumber", IsNullable = false)]
        public string serialNumber { get; set; }
    }
}
