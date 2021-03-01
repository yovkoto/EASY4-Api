using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Billing
{
    public enum EBillType
    {
        NO, COMPLETE, SHORTENED
    }

    public enum EBillSubscriptionType
    {
        MONTHLY, DISABLED
    }

    public class Bill
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public EBillType type { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty("subscription_type")]
        public EBillSubscriptionType subscriptionType { get; set; }
    }
}
