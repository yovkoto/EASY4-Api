namespace Light.Easy.Web.Otelo.Domain.Model
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Enums;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;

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
        public string DebuggerInfo
        {
            get
            {
                return string.Join(";", this.CriteriaTariffIdentifiers ?? new List<string>());
            }
        }

        [JsonIgnore]
        public EBusinessCase BusinessCaseFromContext
        {
            get
            {
                if (this.Context == EPromotionContext.changeTarif)
                {
                    return EBusinessCase.tw;
                }
                else if (this.Context == EPromotionContext.renewContract)
                {
                    return EBusinessCase.vvl;
                }

                if (this.Context == EPromotionContext.renewContractAndChangeTarif)
                {
                    return EBusinessCase.vvltw;
                }

                if (this.Context == EPromotionContext.registerMember)
                {
                    return EBusinessCase.bnt;
                }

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

    public class List : OperationResponse, IContainsError, IEasyCompatible
    {
        [JsonProperty("bookable_promotions")]
        public List<Promotion> Bookable { get; set; }

        [JsonProperty("inclusive_promotions")]
        public List<Promotion> Inclusive { get; set; }

        [JsonProperty("implicit_promotions")]
        public List<Promotion> Implicito { get; set; }

        [JsonProperty("removed_by_segment_check")]
        public List<string> RemovedBySegmentCheck { get; set; }

        [JsonProperty("rejected_promotions")]
        public List<Promotion> RejectedPromotions { get; set; }

        public object GetDataWithoutVaucher()
        {
            var res = new List<Promotion>();

            if (this.Bookable != null)
            {
                this.Bookable.ForEach(x => x.PromotionType = EPromotionType.bookable);
                res.AddRange(this.Bookable);
            }

            if (this.Inclusive != null)
            {
                this.Inclusive.ForEach(x => x.PromotionType = EPromotionType.inclusive);
                res.AddRange(this.Inclusive);
            }

            if (this.Implicito != null)
            {
                this.Implicito.ForEach(x => x.PromotionType = EPromotionType.implicito);
                res.AddRange(this.Implicito);
            }

            // if (this.RejectedPromotions != null)
            // {
            //    this.RejectedPromotions.ForEach(x => x.PromotionType = EPromotionType.implicito);
            //    res.AddRange(this.RejectedPromotions);
            // }
            return res;
        }

        public object GetData()
        {
            // if (this.RemovedBySegmentCheck != null)
            // {
            //    var resVoucherCode = new List<string>();
            //    resVoucherCode = this.RemovedBySegmentCheck;
            //    return resVoucherCode;
            // }
            if (this.RejectedPromotions != null)
            {
                var resVoucherCode = new List<string>();
                resVoucherCode = this.RejectedPromotions.Select(x => x.Id.ToString()).ToList();
                return resVoucherCode;
            }

            return this.GetDataWithoutVaucher();
        }
    }
}
