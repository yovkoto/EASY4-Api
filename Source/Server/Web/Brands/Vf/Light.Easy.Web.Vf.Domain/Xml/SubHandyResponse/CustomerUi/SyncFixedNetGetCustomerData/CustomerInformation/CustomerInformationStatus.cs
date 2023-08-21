namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation
{
    using System;

    [Serializable]
    public class CustomerInformationStatus
    {
        public BillingAccountStatus billingAccountStatus { get; set; }

        public CustomerType customerType { get; set; }
    }
}
