namespace Light.Easy.DigitalSigner.Domain.Model
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Serialization;
    using Light.Easy.Domain.Common.Extensions;

    /// <summary>
    /// This represents the Pares XML header file.
    /// </summary>
    [Serializable]
    public class ConfirmSessionParam
    {
        [XmlElement("key")]
        public string Key { get; set; }

        [XmlElement("value")]
        public string Value { get; set; }
    }

    public enum EConfirmParamKey
    {
        ORDER_ID,
        BAN,
        NDC_MSISDN,
        ARCNUMBER
    }

    public enum EConfirmDocumentStatus
    {
        EASYPORTAL_PAD_SIGNED,
        NO_SIGNATURES
    }

    public enum EConfirmDocumentIdentifier
    {
        UNDEFINED,
        /// <summary>
        /// mob options
        /// </summary>
        EPOS_CUSTOMER_DATA,
        /// <summary>
        /// mob act
        /// Red+ BNT
        /// BNT mit Vodafone Hardware
        /// </summary>
        EPOS_ACTIVATION,
        /// <summary>
        /// mob port
        /// Red+ Portierung
        /// Belated Porting
        /// </summary>
        EPOS_PORTING,
        /// <summary>
        /// mob dc change
        /// Red+ DC-Wechsel
        /// </summary>
        EPOS_DC_TRANSITION,
        /// <summary>
        /// mob vvl
        /// VVL mit Vodafone Hardware
        /// </summary>
        EPOS_PROLONGATION,
        /// <summary>
        /// mob prepaid act
        /// </summary>
        EPOS_CALLYA_REG,
        /// <summary>
        /// mob prepaid port
        /// </summary>
        EPOS_CALLYA_PORTING,
        /// <summary>
        /// dsl act
        /// </summary>
        EPOS_FN_ACTIVATION,
        /// <summary>
        /// dsl port
        /// </summary>
        EPOS_FN_TRANSITION,
        LEGI_SCAN
    }

    [Serializable]
    public class ConfirmSessionDocument
    {
        [XmlElement("identifier")]
        public string Identifier { get; set; }

        [XmlElement("status")]
        public string Status { get; set; }

        [XmlIgnore]
        public EConfirmDocumentIdentifier DocumentIdentifier
        {
            get { return this.Identifier.ToEnum<EConfirmDocumentIdentifier>(EConfirmDocumentIdentifier.UNDEFINED); }
            set { this.Identifier = value.ToString(); }
        }

        [XmlIgnore]
        public EConfirmDocumentStatus DocumentStatus
        {
            get { return this.Status.ToEnum<EConfirmDocumentStatus>(EConfirmDocumentStatus.EASYPORTAL_PAD_SIGNED); }
            set { this.Status = value.ToString(); }
        }

        [XmlArray("pageNames")]
        [XmlArrayItem("pageName")]
        public List<string> PageNames { get; set; }
    }

    [Serializable]
    public class ConfirmSession
    {
        [XmlElement("sessionId")]
        public string SessionId { get; set; }

        [XmlElement("sessionDate")]
        public string SessionDate { get; set; }

        [XmlArray("params")]
        [XmlArrayItem("param")]
        public List<ConfirmSessionParam> Params { get; set; }

        [XmlArray("documents")]
        [XmlArrayItem("document")]
        public List<ConfirmSessionDocument> Documents { get; set; }
    }
}
