using Newtonsoft.Json;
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
        public EBillType type { get; set; }

        [JsonProperty("subscription_type")]
        public EBillSubscriptionType subscriptionType { get; set; }
    }
}
