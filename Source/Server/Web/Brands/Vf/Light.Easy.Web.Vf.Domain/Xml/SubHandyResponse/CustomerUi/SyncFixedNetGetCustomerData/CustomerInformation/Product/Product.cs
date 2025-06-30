namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable()]
    public class Product : ProductBase
    {
        [XmlElement(ElementName = "serialNumber", IsNullable = false)]
        public string serialNumber { get; set; }

        public int minimumContractDuration { get; set; }

        public InstallationSite installationSite { get; set; }

        public VoiceProductOfferingOccurrence voice_ProductOfferingOccurrence { get; set; }

        public InternetFlatProductOfferingOccurrence internetFlat_ProductOfferingOccurrence { get; set; }

        public SecurityProductOfferingOccurrence security_ProductOfferingOccurrence { get; set; }

        [XmlElement(ElementName = "hardware_ProductOfferingOccurrence")]
        public List<HardwareProductOfferingOccurrence> hardware_ProductOfferingOccurrence { get; set; }

        //[XmlIgnore]
        public bool? masteredInAO { get; set; }

        public bool ShouldSerializemasteredInAO() => this.masteredInAO != null;

        public string contractDurationEnd { get; set; }

        public string contractStartDate { get; set; }

        public string signDate { get; set; }
    }
}
