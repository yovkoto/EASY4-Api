namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class HardwareProduct
    {
        [XmlElement(ElementName = "serialNumber", IsNullable = false)]
        public string serialNumber { get; set; }
        public string subOrderID { get; set; }

        public string hwCode { get; set; }

        public string name { get; set; }

        public string type { get; set; }

        [XmlElement(ElementName = "orderReason", IsNullable = false)]
        public string orderReason { get; set; } = "Backendversand Miete";

        public bool subventionIndicator { get; set; }

        [XmlElement(ElementName = "serviceCode", IsNullable = false)]
        public string serviceCode { get; set; }

        public bool rented { get; set; }
    }
}
