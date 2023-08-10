namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation
{
    using System;

    [Serializable()]
    public class PrivateCustomer
    {
        public Customer individual { get; set; }

        public ContactMedium contactMedium { get; set; }

        public Address address { get; set; }
    }
}
