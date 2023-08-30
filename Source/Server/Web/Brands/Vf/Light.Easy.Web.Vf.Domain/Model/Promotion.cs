namespace Light.Easy.Web.Vf.Domain.Model
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Collections.Generic;
    using System.Diagnostics;

    [DebuggerDisplay("ID {Id} for {context} with tariff {DebuggerInfo}")]
    public class Promotion
    {
        [JsonProperty("promotion_id")]
        public int Id { get; set; }

        public string Name { get; set; }

        public List<Incentive> Incentives { get; set; }

        /// <summary>
        /// e.g. registerMemeber
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public EPromotionContext Context { get; set; }

        // [JsonIgnore]
        public EPromotionType PromotionType { get; set; }

        [JsonProperty("criteria_tariff_identifiers")]
        public IEnumerable<string> CriteriaTariffIdentifiers { get; set; }

        [JsonIgnore]
        public string DebuggerInfo => string.Join(";", this.CriteriaTariffIdentifiers ?? new List<string>());

        [JsonIgnore]
        public EBusinessCase BusinessCaseFromContext
        {
            get
            {
                if (this.Context == EPromotionContext.changeTarif)
                    return EBusinessCase.tw;
                else if (this.Context == EPromotionContext.renewContract)
                    return EBusinessCase.vvl;

                if (this.Context == EPromotionContext.renewContractAndChangeTarif)
                    return EBusinessCase.vvltw;

                if (this.Context == EPromotionContext.registerMember)
                    return EBusinessCase.bnt;

                return EBusinessCase.undefined;
            }
        }

        [JsonProperty("criteria_tariff_option_ids")]
        public IEnumerable<string> CriteriaTariffOptions { get; set; }

        [JsonProperty("criteria_hardware_classes")]
        public IEnumerable<string> CriteriaHardware { get; set; }

        [JsonProperty("not_bookable_with")]
        public IEnumerable<int?> NotBookableWith { get; set; }
    }
}
