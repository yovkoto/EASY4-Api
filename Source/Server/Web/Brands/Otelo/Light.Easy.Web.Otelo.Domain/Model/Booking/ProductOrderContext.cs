namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class ProductOrderContext
    {
        [JsonRequired]
        [JsonProperty("customer_ip")]
        public string CustomerIp { get; set; }

        [JsonRequired]
        [JsonProperty("browser_agent")]
        public string UserAgent { get; set; }

        [JsonRequired]
        [JsonProperty("retailer_id")]
        public string RetailerId { get; set; }

        [JsonProperty("publisher_id")]
        public string PublisherId { get; set; }

        [JsonProperty("campaing_id")]
        public string CampaignId { get; set; }

        public string Gan { get; set; }

        [JsonProperty("nba_offer_identifier")]
        public string NbaOffer { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EMarket Market { get; set; }

        [JsonProperty(PropertyName = "inception_date", NullValueHandling = NullValueHandling.Ignore)]

        // [PostParameter(Name = "inception_date", NullValueHandling = NullValueHandlingPost.Ignore, Format = "yyyy-MM-dd")]
        // [Automap]
        public string InceptionDate { get; set; }

        public ProductOrderContext ShallowCopy()
        {
            return (ProductOrderContext)this.MemberwiseClone();
        }
    }
}
