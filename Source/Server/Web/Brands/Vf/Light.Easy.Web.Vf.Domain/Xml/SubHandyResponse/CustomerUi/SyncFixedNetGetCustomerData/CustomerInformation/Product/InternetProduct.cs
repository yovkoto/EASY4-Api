namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation.Product
{
    using System;
    using System.Xml.Serialization;

    [Serializable()]
    public class InternetProduct
    {
        [XmlElement(ElementName = "serialNumber", IsNullable = false)]
        public string serialNumber { get; set; }

        public string subOrderID { get; set; }

        public bool? paperFlag { get; set; }

        public string bandwidth { get; set; }

        [XmlElement(ElementName = "accessTechnology", IsNullable = false)]
        public string accessTechnology { get; set; }

        public string offeredAccessTechnology { get; set; }

        public DateTime? plannedInstallationDate { get; set; } = null;

        public DateTime? committedInstallationDate { get; set; } = null;

        [XmlElement(ElementName = "milestone", IsNullable = false)]
        public ResponseStatusMilestone milestone { get; set; }

        public DateTime? confirmedInstallationDate { get; set; } = null;

        public bool ShouldSerializeplannedInstallationDate() => this.plannedInstallationDate.HasValue;

        public bool ShouldSerializecommittedInstallationDate() => this.committedInstallationDate.HasValue;

        public bool ShouldSerializeconfirmedInstallationDate() => this.confirmedInstallationDate.HasValue;

        public bool ShouldSerializepaperFlag() => this.paperFlag != null;
    }
}
