namespace Light.Easy.Web.Otelo.Domain.Model.Billing
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public enum EBillType
    {
        // for mapping throug int with easy3
        DUMMY,
        COMPLETE,
        SHORTENED,
        NO
    }

    public enum EBillSubscriptionType
    {
        MONTHLY,
        DISABLED
    }

    public class Bill
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public EBillType Type { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty("subscription_type")]
        public EBillSubscriptionType SubscriptionType { get; set; }
    }
}
