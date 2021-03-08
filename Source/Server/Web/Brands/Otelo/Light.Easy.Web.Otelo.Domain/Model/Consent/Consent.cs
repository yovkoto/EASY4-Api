namespace Light.Easy.Web.Otelo.Domain.Model.Consent
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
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

    public class Consents : BaseModel<object>, IContainsError
    {
        [JsonProperty(PropertyName = "contract_terms_version")]
        public string contractTermVersion { get; set; }

        [JsonProperty(PropertyName = "document_templates")]
        public List<ConsentDocumentTemplate> templates { get; set; }

        [JsonProperty(PropertyName = "consent_texts")]
        public List<ConsentText> texts { get; set; }
    }

    public class ConsentVersion { 
        public string name { get; set; }

        public string version { get; set; }    
    }

    public class ConsentDocumentTemplate : ConsentVersion
    {

    }

    public class ConsentText : ConsentVersion
    {
        [JsonIgnore]
        public double TextVersion
        {
            get
            {
                return double.Parse(string.IsNullOrEmpty(version) ? "-999" : version);
            }
        }

        public string text { get; set; }

        public string hash { get; set; }

        [JsonProperty(PropertyName = "consent_type")]
        public string type { get; set; }
    }

    public class CustomerConsents 
    {
        public string channel { get; set; }

        [JsonProperty(PropertyName = "sub_channel")]
        public string subChannel { get; set; }

        [JsonProperty(PropertyName = "user_id")]
        public string userId { get; set; }

        [JsonProperty(PropertyName = "marketing_blacklist")]
        public string blacklist { get; set; }

        [JsonProperty(PropertyName = "update_consents")]
        public List<CustomerConsentsUpdate> updateConsents { get; set; }
    }

    public class CustomerConsentsUpdate
    {
        [JsonProperty(PropertyName = "consent_type")]
        public string type { get; set; }

        [JsonProperty(PropertyName = "selected_ad_channels")]
        public List<string> adChannels { get; set; }

        [JsonProperty(PropertyName = "consent_date")]
        public string consentDate { get; set; }

        [JsonProperty(PropertyName = "consent_text_hash")]
        public string hash { get; set; }
    }

    public class AddChanel
    {
        [JsonProperty(PropertyName = "channel")]
        public string channel { get; set; }

        [JsonProperty(PropertyName = "sub_channel")]
        public string subChannel { get; set; }

        [JsonProperty(PropertyName = "user_id")]
        public string userId { get; set; }

        [JsonProperty(PropertyName = "change_date")]
        public string changeDate { get; set; }

        [JsonProperty(PropertyName = "ad_channel_type")]
        public string adChanelType { get; set; }

        [JsonIgnore]
        public DateTime Changed
        {
            get
            {
                return DateTime.ParseExact(changeDate, Defaults.DefaultDateFormatIso, CultureInfo.InvariantCulture);
            }
        }

        [JsonIgnore]
        public bool IsSelected { get; set; }
    }

    public class Gdpr
    {
        public List<GdprEntry> entries { get; set; }
    }

    [Serializable()]
    public class GdprEntry
    {
        public string name { get; set; }

        public string value { get; set; }
    }
}
