using Light.Easy.Domain.Common.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Data.DTO
{
    public class TopupDTO
    {
        public TopupSingleDTO single { get; set; }

        public TopupAutoDTO auto { get; set; }
    }

    public class TopupSingleDTO
    {
        [JsonProperty("possible_single_topups")]
        public List<int> possible { get; set; }

        [JsonProperty("paypal_payment_allowed")]
        public bool paypalAllowed { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty("preferred_payment_type")]
        public EPaymentType preferredPaymentType { get; set; }
    }

    public class TopupAutoDTO
    {
        public int amount { get; set; }

        public int trigger { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EToupupAutoType type { get; set; }
    }
}
