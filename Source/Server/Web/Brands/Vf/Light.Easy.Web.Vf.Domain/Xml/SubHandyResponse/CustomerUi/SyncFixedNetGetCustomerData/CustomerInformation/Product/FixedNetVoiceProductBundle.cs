namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer;
    using System.Xml.Serialization;
    using System;

    [Serializable()]
    public class FixedNetVoiceProductBundle
    {
        public string subOrderID { get; set; }

        public FixedNetVoiceAccessProduct fixedNetVoiceAccess_Product { get; set; }

        [XmlElement(ElementName = "chargingOptions_Product", IsNullable = false)]
        public ChargingOptionsProduct chargingOptions_Product { get; set; }
    }
}
