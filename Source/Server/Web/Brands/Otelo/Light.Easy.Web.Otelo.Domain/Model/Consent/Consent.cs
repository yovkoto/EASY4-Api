namespace Light.Easy.Web.Otelo.Domain.Model.Consent
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    public class OrderingConsent
    {
        [JsonProperty("ad_consent")]
        public bool Advertising { get; set; }

        [JsonProperty("pass_data")]
        public bool PassData { get; set; }

        [JsonProperty("contract_terms_accepted")]
        public bool ContractTermsAccepted { get; set; }

        [JsonProperty("contract_terms_version")]
        public string ContractTermsVersion { get; set; }
    }

    public class ConsentsModel : BaseModelContext<object>, IContainsError
    {
        [JsonProperty(PropertyName = "contract_terms_version")]
        public string ContractTermVersion { get; set; }

        [JsonProperty(PropertyName = "document_templates")]
        public List<ConsentDocumentTemplate> Templates { get; set; }

        [JsonProperty(PropertyName = "consent_texts")]
        public List<ConsentText> Texts { get; set; }
    }

    public class CustomerConsentsModel : ConsentsModel
    {
        public List<ConsentChannels> Consents { get; set; }
    }

    public class ConsentDocumentTemplate : ConsentVersion
    {

    }

    public class Gdpr
    {
        public List<GdprEntry> Entries { get; set; }
    }

    [Serializable()]
    public class GdprEntry
    {
        public string Name { get; set; }

        public string Value { get; set; }
    }
}
