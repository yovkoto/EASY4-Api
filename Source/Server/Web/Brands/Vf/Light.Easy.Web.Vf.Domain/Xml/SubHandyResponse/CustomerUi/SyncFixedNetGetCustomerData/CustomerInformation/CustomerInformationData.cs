namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation
{
    using System;

    [Serializable]
    public class CustomerInformationData
    {
        public string userPassword { get; set; }

        public DataProtection dataProtection { get; set; }

        public BillingAccount billingAccount { get; set; }

        public CustomerAsIs customerAsIs { get; set; }

        public CustomerInformationStatus customerInformationStatus { get; set; }
    }
}
