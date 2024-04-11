namespace Light.Easy.Dsl.Domain.Xml
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable]
    public class ActivationItem
    {
        public string desiredDate { get; set; }

        public string signDate { get; set; }

        public ProductRecipient productRecipient { get; set; }

        public string subOrderID { get; set; }

        public Product productOfferingOccurrenceToBe { get; set; }
    }

    [Serializable]
    public class ExistingActivationItem
    {
        public string signDate { get; set; }

        public ExistingProduct productOfferingOccurrenceAsIs { get; set; }

        public ExistingProduct productOfferingOccurrenceToBe { get; set; }
    }

    [Serializable]
    public class Tariffoption
    {
        public string code { get; set; }

        /// <summary>
        /// duration in months.
        /// </summary>
        public int minDuration { get; set; }

        public DateTime minDurationEndDate { get; set; }

        public DateTime terminationDate { get; set; }
    }

    [Serializable]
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

        // [XmlIgnore]
        public bool? masteredInAO { get; set; }

        public bool ShouldSerializemasteredInAO()
        {
            return this.masteredInAO == null ? false : true;
        }

        public string contractDurationEnd { get; set; }

        public string contractStartDate { get; set; }

        public string signDate { get; set; }
    }

    [Serializable]
    public class ExistingProduct
    {
        [XmlElement(Order = 1)]
        public string serialNumber { get; set; }

        [XmlElement(Order = 2)]
        public string productOfferingCode { get; set; }

        [XmlElement(Order = 3)]
        public string productOfferingName { get; set; }

        [XmlElement(Order = 4)]
        public int minimumContractDuration { get; set; }

        [XmlElement(Order = 5)]
        public bool? resetContractStartDate { get; set; }

        [XmlElement(Order = 6)]
        public InstallationSite installationSite { get; set; }

        [XmlElement(Order = 7)]
        public VoiceProductOfferingOccurrence voice_ProductOfferingOccurrence { get; set; }

        [XmlElement(Order = 8)]
        public InternetFlatProductOfferingOccurrence internetFlat_ProductOfferingOccurrence { get; set; }

        [XmlElement(Order = 9, IsNullable = false)]
        public SecurityProductOfferingOccurrence security_ProductOfferingOccurrence { get; set; }

        [XmlElement(ElementName = "hardware_ProductOfferingOccurrence", Order = 10)]
        public List<HardwareProductOfferingOccurrence> hardware_ProductOfferingOccurrence { get; set; }

        [XmlElement(Order = 11)]
        public bool? masteredInAO { get; set; }

        public bool ShouldSerializeresetContractStartDate() // v.g. prevent unwanted bool xml props from serialization, an alternative to IsNullable = false
        {
            return this.resetContractStartDate == null ? false : true;
        }

    }

    [Serializable]
    public class ProductBase
    {
        public string productOfferingCode { get; set; }

        public string productOfferingName { get; set; }
    }

    [Serializable]
    public class InstallationSite
    {
        public Address address { get; set; }

        public House detachedHouse { get; set; }

        public AppartmentHouse appartmentHouse { get; set; }

        public DeviantOwner accessOwner { get; set; }

        public AccessOwner previousAccessOwner { get; set; }

        public AccessNumber previousAccessNumber { get; set; }

        public bool moveWithPorting { get; set; }
    }

    [Serializable]
    public class DeviantOwner
    {
        public AccessOwner individual { get; set; }

        public Address address { get; set; }
    }

    [Serializable]
    public class AccessOwner
    {
        public string salutation { get; set; }

        public string title { get; set; }

        public string forename { get; set; }

        public string name { get; set; }

        public string birthDate { get; set; }
    }

    [Serializable]
    public class AccessNumber
    {
        public string areaCode { get; set; }

        public string localNumber { get; set; }
    }

    [Serializable]
    public class AppartmentHouse : House
    {
        public string entranceLocation { get; set; }

        public string appartmentLocation { get; set; }

        public string floor { get; set; }
    }

    [Serializable]
    public class House
    {
        public string details { get; set; }

        public bool ShouldSerializedetails()
        {
            return !string.IsNullOrEmpty(this.details);
        }
    }

    [Serializable]
    public partial class SecurityProductOfferingOccurrence
    {
        public string productOfferingCode { get; set; }

        public string productOfferingName { get; set; }

        public string minimumContractDuration { get; set; }

        public ProductPrice productPrice { get; set; }

        public SecurityPackageProduct securityPackage_Product { get; set; }
    }

    [Serializable]
    public partial class SecurityPackageProduct
    {
        public string subOrderID { get; set; }
    }

    [Serializable]
    public class InternetFlatProductOfferingOccurrence : ProductBase
    {
        public ProductPrice productPrice { get; set; }

        public InternetProduct internet_Product { get; set; }
    }

    [Serializable]
    public class HardwareProductOfferingOccurrence
    {
        public HardwareProduct hw_Product { get; set; }
    }

    [Serializable]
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

    [Serializable]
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

        public bool ShouldSerializeplannedInstallationDate()
        {
            return this.plannedInstallationDate.HasValue;
        }

        public bool ShouldSerializecommittedInstallationDate()
        {
            return this.committedInstallationDate.HasValue;
        }

        public bool ShouldSerializeconfirmedInstallationDate()
        {
            return this.confirmedInstallationDate.HasValue;
        }

        public bool ShouldSerializepaperFlag()
        {
            return this.paperFlag == null ? false : true;
        }
    }

    [Serializable]
    public class VoiceProductOfferingOccurrence : ProductBase
    {
        public ProductPrice productPrice { get; set; }

        public FixedNetVoiceProductBundle fixedNetVoice_ProductBundle { get; set; }
    }

    [Serializable]
    public class FixedNetVoiceProductBundle
    {
        public string subOrderID { get; set; }

        public FixedNetVoiceAccessProduct fixedNetVoiceAccess_Product { get; set; }

        [XmlElement(ElementName = "chargingOptions_Product", IsNullable = false)]
        public ChargingOptionsProduct chargingOptions_Product { get; set; }
    }

    [Serializable]
    public class ChargingOptionsProduct
    {
        public string subOrderID { get; set; }

        [XmlElement("tariffOption")]
        public List<ChargingTariffOption> tariffOptions { get; set; }
    }

    [Serializable]
    public class ChargingTariffOption
    {
        public string code { get; set; }

        public int minDuration { get; set; }
    }

    [Serializable]
    public class FixedNetVoiceAccessProduct
    {
        [XmlElement(ElementName = "serialNumber", IsNullable = false)]
        public string serialNumber { get; set; }

        public string subOrderID { get; set; }

        public string connectionType { get; set; }

        [XmlElement(ElementName = "multimediaPort", IsNullable = false)]
        public string multimediaPort { get; set; }

        // [XmlElement(ElementName = "clir", IsNullable = false)]
        // [DefaultValue(null)]
        // [XmlIgnore]
        public bool? clir { get; set; }

        public bool ShouldSerializeclir() // v.g. prevent unwanted bool xml props from serialization, an alternative to IsNullable = false
        {
            return this.clir == null ? false : true;
        }

        [XmlElement(ElementName = "block0900", IsNullable = false)]
        public string block0900 { get; set; }

        [XmlElement(ElementName = "blockNonEU", IsNullable = false)]
        public string blockNonEU { get; set; }

        [XmlElement(ElementName = "blockForeignCountry", IsNullable = false)]
        public string blockForeignCountry { get; set; }

        /// <summary>
        /// areacode aus Verfügbarkeitsabfrage.
        /// </summary>
        ///
        [XmlElement(ElementName = "localAreaCode", IsNullable = false)]
        public string localAreaCode { get; set; }

        /// <summary>
        /// asb aus Verfügbarkeitsabfrage.
        /// </summary>
        ///
        [XmlElement(ElementName = "accessAreaCode", IsNullable = false)]
        public string accessAreaCode { get; set; }

        /// <summary>
        /// Pflichtfeld bei Portierung, Wert immer "0", Nicht zeigen im UI.
        /// </summary>
        [XmlElement(ElementName = "additionalAccessNumberCount", IsNullable = false)]
        public string additionalAccessNumberCount { get; set; }

        /// <summary>
        /// Pflichtfeld bei Portierung, Wert immer "Analog", Nicht zeigen im UI.
        /// </summary>
        [XmlElement(ElementName = "currentAccess", IsNullable = false)]
        public string currentAccess { get; set; }

        /// <summary>
        /// Pflichtfeld bei Portierung, ID beschriebt den aktuellen Anbieter, Lister der IDs mit den jeweiligen Anbietern liegt vor. Als Dropdown im UI zu zeigen, Feldname in UI = Name des Anbieter.
        /// </summary>
        [XmlElement(ElementName = "currentCarrier", IsNullable = false)]
        public string currentCarrier { get; set; }

        [XmlElement("accessNumber", IsNullable = false)]
        public List<DslNumber> accessNumber { get; set; }

        [XmlElement("currentAccessNumber", IsNullable = false)]
        public List<DslNumber> currentAccessNumber { get; set; }

        public string keepExistingVoIPNumbers { get; set; }
    }

    // [Serializable()]
    // public class FixedNetVoiceAccessExistingProduct
    // {

    // public string serialNumber { get; set; }
    //    public string subOrderID { get; set; }

    // public string connectionType { get; set; }

    // public string multimediaPort { get; set; }

    // [XmlElement("accessNumber")]
    //    public List<DslNumber> accessNumber { get; set; }
    // }
    [Serializable]
    public class DslNumber
    {
        public string areaCode { get; set; }

        public string localNumber { get; set; }
    }

    [Serializable]
    public class ProductPrice
    {
        public string name { get; set; }

        public string type { get; set; }
    }
}
