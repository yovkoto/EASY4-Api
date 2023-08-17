namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer;
    using System;

    [Serializable]
    public class DeviantOwner
    {
        public AccessOwner individual { get; set; }
        public Address address { get; set; }
    }
}
