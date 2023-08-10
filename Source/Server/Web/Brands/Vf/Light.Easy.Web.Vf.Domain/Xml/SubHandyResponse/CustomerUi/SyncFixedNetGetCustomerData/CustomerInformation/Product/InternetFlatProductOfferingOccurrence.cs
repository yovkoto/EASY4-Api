namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using System;

    [Serializable()]
    public class InternetFlatProductOfferingOccurrence : ProductBase
    {
        public ProductPrice productPrice { get; set; }

        public InternetProduct internet_Product { get; set; }
    }
}
