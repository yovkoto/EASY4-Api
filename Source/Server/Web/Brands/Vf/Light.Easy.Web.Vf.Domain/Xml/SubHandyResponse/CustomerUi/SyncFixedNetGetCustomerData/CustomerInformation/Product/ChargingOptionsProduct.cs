namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using System;

    [Serializable]
    public class ChargingOptionsProduct
    {
        public string subOrderID { get; set; }


        [XmlElement("tariffOption")]
        public List<ChargingTariffOption> tariffOptions { get; set; }
    }
}
