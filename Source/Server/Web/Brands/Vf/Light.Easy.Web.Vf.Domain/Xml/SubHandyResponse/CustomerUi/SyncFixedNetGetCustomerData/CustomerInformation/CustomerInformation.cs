namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation
{
    using System;

    [Serializable]
    public class CustomerInformation
    {
        public CustomerInformationData customerInformationData { get; set; }

        public CustomerInformationStatus customerInformationStatus { get; set; }

        public string customerNumber { get; set; }

        public string customerBan { get; set; }

        public Product.Product productOfferingSubscription { get; set; }
    }
}
