using Light.Easy.Web.Otelo.Domain.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model
{
    public class Incentive
    {
        /// <summary>
        /// e.g. credit/debit
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public EIncentiveType Type { get; set; }

        public string Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EIncentiveTargetType Target { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty("target_fee_type")]
        public EIncentiveCreditFeeType TargetFeeType { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty("target_entity")]
        public EIncentiveCreditTargetEntityType TargetEntityType { get; set; }

        // for credit
        public int Discount { get; set; }

        // for volume
        public decimal Amount { get; set; }

        // for service
        public string Service { get; set; }
    }
}
