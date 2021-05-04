namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;

    public class TopupSingle : TopupSingleDTO
    {
        [JsonProperty("topup_amount")]
        public int UpdateAmount { get; set; }
    }

    public class TopupSingleUpdate
    {
        [JsonProperty("topup_amount")]
        public long TopupAmount { get; set; }

        [JsonProperty("paypal")]
        public bool Paypal { get; set; }

        [JsonProperty("paypal_transaction_id")]
        public string PaypalTransactionId { get; set; }

        [JsonProperty("user_agent")]
        public string UserAgent { get; set; }

        [JsonProperty("user_ip")]
        public string UserIp { get; set; }
    }
}
