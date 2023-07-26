namespace Light.Easy.Domain.Shared.Models
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using Light.Easy.Domain.Common;
    using Newtonsoft.Json;

    /// <summary>
    /// This class represents what type of advertisment a customer is accepting
    /// </summary>
    public class OrderConsent
    {
        public bool Advertising { get; set; }

        public bool ShareData { get; set; }

        public bool ContractTerms { get; set; }

        public string ContractTermsVersion { get; set; }
    }

    public class ConsentsDTO
    {
        public List<ConsentText> Texts { get; set; }

        public List<ConsentChannels> Consents { get; set; }

        public bool TermsChanged { get; set; }
    }

    public class ConsentVersion
    {
        public string Name { get; set; }

        public string Version { get; set; }
    }

    public class ConsentText : ConsentVersion
    {
        [JsonIgnore]
        public double TextVersion
        {
            get
            {
                return double.Parse(string.IsNullOrEmpty(this.Version) ? "-999" : this.Version);
            }
        }

        public string Text { get; set; }

        public string Hash { get; set; }

        [JsonProperty(PropertyName = "consent_type")]
        public string Type { get; set; }
    }

    public class CustomerConsents
    {
        public string Channel { get; set; }

        [JsonProperty(PropertyName = "sub_channel")]
        public string SubChannel { get; set; }

        [JsonProperty(PropertyName = "user_id")]
        public string UserId { get; set; }

        [JsonProperty(PropertyName = "marketing_blacklist")]
        public string Blacklist { get; set; }

        [JsonProperty(PropertyName = "update_consents")]
        public List<ConsentChannels> UpdateConsents { get; set; }
    }

    public class CustomerConsentsUpdate : CustomerConsents
    {
        [JsonProperty(PropertyName = "update_consents")]
        public List<ConsentChannelsUpdate> UpdateConsents { get; set; }
    }

    public class ConsentChannels
    {
        [JsonProperty(PropertyName = "consent_type")]
        public string Type { get; set; }

        [JsonProperty(PropertyName = "selected_ad_channels")]
        public List<AddChanel> SelectedAdChannels { get; set; }

        [JsonProperty(PropertyName = "not_selected_ad_channels")]
        public List<AddChanel> NotSelectedAdChannels { get; set; }

        [JsonProperty(PropertyName = "consent_date")]
        public string ConsentDate { get; set; }

        [JsonProperty(PropertyName = "consent_text_hash")]
        public string Hash { get; set; }
    }

    public class ConsentChannelsUpdate : ConsentChannels
    {
        [JsonProperty(PropertyName = "selected_ad_channels")]
        public new List<string> SelectedAdChannels { get; set; }

        [JsonProperty(PropertyName = "not_selected_ad_channels")]
        public new List<string> NotSelectedAdChannels { get; set; }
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
                return DateTime.ParseExact(this.ChangeDate, Defaults.DefaultDateFormatIso, CultureInfo.InvariantCulture);
            }
        }

        [JsonIgnore]
        public bool IsSelected { get; set; }
    }
}
