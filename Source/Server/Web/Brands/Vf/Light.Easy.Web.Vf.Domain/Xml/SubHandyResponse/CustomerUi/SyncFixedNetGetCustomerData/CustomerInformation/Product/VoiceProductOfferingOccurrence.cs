namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using System;

    [Serializable()]
    public class VoiceProductOfferingOccurrence : ProductBase
    {
        public ProductPrice productPrice { get; set; }

        public FixedNetVoiceProductBundle fixedNetVoice_ProductBundle { get; set; }
    }
}
