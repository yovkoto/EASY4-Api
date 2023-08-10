namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using System;

    [Serializable()]
    public partial class SecurityProductOfferingOccurrence
    {
        public string productOfferingCode { get; set; }

        public string productOfferingName { get; set; }

        public string minimumContractDuration { get; set; }

        public ProductPrice productPrice { get; set; }

        public SecurityPackageProduct securityPackage_Product { get; set; }
    }
}
