namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class ProductOrderContext
    {
        [JsonRequired]
        [JsonProperty("customer_ip")]
        public string customerIp { get; set; }

        [JsonRequired]
        [JsonProperty("browser_agent")]
        public string userAgent { get; set; }

        [JsonRequired]
        [JsonProperty("retailer_id")]
        public string retailerId { get; set; }

        [JsonProperty("publisher_id")]
        public string publisherId { get; set; }

        [JsonProperty("campaing_id")]
        public string campaignId { get; set; }

        public string gan { get; set; }

        [JsonProperty("nba_offer_identifier")]
        public string nbaOffer { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EMarket market { get; set; }

        public ProductOrderContext ShallowCopy()
        {
            return (ProductOrderContext) this.MemberwiseClone();
        }
    }
}
