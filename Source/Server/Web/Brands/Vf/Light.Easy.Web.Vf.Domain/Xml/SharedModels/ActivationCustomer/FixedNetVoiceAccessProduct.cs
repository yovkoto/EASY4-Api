namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable()]
    public class FixedNetVoiceAccessProduct
    {
        [XmlElement(ElementName = "serialNumber", IsNullable = false)]
        public string serialNumber { get; set; }
        public string subOrderID { get; set; }

        public string connectionType { get; set; }

        [XmlElement(ElementName = "multimediaPort", IsNullable = false)]
        public string multimediaPort { get; set; }

        //[XmlElement(ElementName = "clir", IsNullable = false)]
        //[DefaultValue(null)]
        // [XmlIgnore]
        public bool? clir { get; set; }

        public bool ShouldSerializeclir() => this.clir != null;

        [XmlElement(ElementName = "block0900", IsNullable = false)]
        public string block0900 { get; set; }

        [XmlElement(ElementName = "blockNonEU", IsNullable = false)]
        public string blockNonEU { get; set; }

        [XmlElement(ElementName = "blockForeignCountry", IsNullable = false)]
        public string blockForeignCountry { get; set; }

        /// <summary>
        /// areacode aus Verfügbarkeitsabfrage
        /// </summary>
        /// 
        [XmlElement(ElementName = "localAreaCode", IsNullable = false)]
        public string localAreaCode { get; set; }

        /// <summary>
        /// asb aus Verfügbarkeitsabfrage
        /// </summary>
        /// 
        [XmlElement(ElementName = "accessAreaCode", IsNullable = false)]
        public string accessAreaCode { get; set; }

        /// <summary>
        /// Pflichtfeld bei Portierung, Wert immer "0", Nicht zeigen im UI
        /// </summary>
        [XmlElement(ElementName = "additionalAccessNumberCount", IsNullable = false)]
        public string additionalAccessNumberCount { get; set; }

        /// <summary>
        /// Pflichtfeld bei Portierung, Wert immer "Analog", Nicht zeigen im UI
        /// </summary>
        [XmlElement(ElementName = "currentAccess", IsNullable = false)]
        public string currentAccess { get; set; }

        /// <summary>
        /// Pflichtfeld bei Portierung, ID beschriebt den aktuellen Anbieter, Lister der IDs mit den jeweiligen Anbietern liegt vor. Als Dropdown im UI zu zeigen, Feldname in UI = Name des Anbieter
        /// </summary>
        [XmlElement(ElementName = "currentCarrier", IsNullable = false)]
        public string currentCarrier { get; set; }

        [XmlElement("accessNumber", IsNullable = false)]
        public List<DslNumber> accessNumber { get; set; }

        [XmlElement("currentAccessNumber", IsNullable = false)]
        public List<DslNumber> currentAccessNumber { get; set; }

        public string keepExistingVoIPNumbers { get; set; }
    }
}
