namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Collections.Generic;

    public class TopupDTO
    {
        public TopupSingleDTO Single { get; set; }

        public TopupAutoDTO Auto { get; set; }
    }

    public class TopupSingleDTO
    {
        [JsonProperty("possible_single_topups")]
        public List<int> Possible { get; set; }

        [JsonProperty("paypal_payment_allowed")]
        public bool PaypalAllowed { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty("preferred_payment_type")]
        public EPaymentType PreferredPaymentType { get; set; }
    }

    public class TopupAutoDTO
    {
        public int Amount { get; set; }

        public int Trigger { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EToupupAutoType Type { get; set; }
    }
}
