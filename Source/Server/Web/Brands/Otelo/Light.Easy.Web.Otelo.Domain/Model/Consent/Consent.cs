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
        public bool adConsent { get; set; }

        [JsonProperty("pass_data")]
        public bool passData { get; set; }

        [JsonProperty("contract_terms_accepted")]
        public bool contractTermsAccepted { get; set; }

        [JsonProperty("contract_terms_version")]
        public string contractTermsVersion { get; set; }
    }

    public class Consents : BaseModelContext<object>, IContainsError
    {
        [JsonProperty(PropertyName = "contract_terms_version")]
        public string ContractTermVersion { get; set; }

        [JsonProperty(PropertyName = "document_templates")]
        public List<ConsentDocumentTemplate> Templates { get; set; }

        [JsonProperty(PropertyName = "consent_texts")]
        public List<ConsentText> Texts { get; set; }
    }

    public class ConsentDocumentTemplate : ConsentVersion
    {

    }

    public class AddChanel
    {
        [JsonProperty(PropertyName = "channel")]
        public string Channel { get; set; }

        [JsonProperty(PropertyName = "sub_channel")]
        public string SubChannel { get; set; }

        [JsonProperty(PropertyName = "user_id")]
        public string UserId { get; set; }

        [JsonProperty(PropertyName = "change_date")]
        public string ChangeDate { get; set; }

        [JsonProperty(PropertyName = "ad_channel_type")]
        public string AdChanelType { get; set; }

        [JsonIgnore]
        public DateTime Changed
        {
            get
            {
                return DateTime.ParseExact(ChangeDate, Defaults.DefaultDateFormatIso, CultureInfo.InvariantCulture);
            }
        }

        [JsonIgnore]
        public bool IsSelected { get; set; }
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
