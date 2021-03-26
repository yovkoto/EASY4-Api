namespace Light.Easy.Domain.Shared.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// This class represents what type of advertisment a customer is accepting
    /// </summary>
    public class OrderConsent
    {
        public bool advertising { get; set; }

        public bool shareData { get; set; }

        public bool contractTerms { get; set; }

        public string contractTermsVersion { get; set; }
    }

    public class ConsentsDTO
    {
        public List<ConsentText> texts { get; set; }

        public List<CustomerConsents> consents { get; set; }
    }

    public class ConsentVersion
    {
        public string name { get; set; }

        public string version { get; set; }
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
}
