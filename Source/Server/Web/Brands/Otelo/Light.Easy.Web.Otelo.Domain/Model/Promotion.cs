namespace Light.Easy.Web.Otelo.Domain.Model
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models.Base;
    using Light.Easy.Web.Otelo.Domain.Enums;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;

    [DebuggerDisplay("ID {id} for {context} with tariff {DebuggerInfo}")]
    public class Promotion
    {
        [JsonProperty("promotion_id")]
        public int id { get; set; }

        public string name { get; set; }

        /// <summary>
        /// e.g. registerMemeber
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public EPromotionContext context { get; set; }

        [JsonIgnore]
        public EPromotionType promotionType { get; set; }

        [JsonProperty("criteria_tariff_identifiers")]
        public IEnumerable<string> criteriaTariffIdentifiers { get; set; }

        [JsonIgnore]
        public string DebuggerInfo
        {
            get
            {
                return string.Join(";", (this.criteriaTariffIdentifiers ?? new List<string>()));
            }
        }

        [JsonIgnore]
        public EBusinessCase BusinessCaseFromContext
        {
            get
            {
                if (this.context == EPromotionContext.changeTarif)
                    return EBusinessCase.tw;
                else if (this.context == EPromotionContext.renewContract)
                    return EBusinessCase.vvl;
                if (this.context == EPromotionContext.renewContractAndChangeTarif)
                    return EBusinessCase.vvltw;
                if (this.context == EPromotionContext.registerMember)
                    return EBusinessCase.bnt;

                return EBusinessCase.undefined;
            }
        }

        [JsonProperty("criteria_tariff_option_ids")]
        public IEnumerable<string> criteriaTariffOptions { get; set; }

        [JsonProperty("criteria_hardware_classes")]
        public IEnumerable<string> criteriaHardware { get; set; }

        [JsonProperty("not_bookable_with")]
        public IEnumerable<int> notBookableWith { get; set; }
    }

    public class PromotionList : OperationResponse, IContainsError, IEasyCompatible
    {
        [JsonProperty("bookable_promotions")]
        public List<Promotion> bookable { get; set; }

        [JsonProperty("inclusive_promotions")]
        public List<Promotion> inclusive { get; set; }

        [JsonProperty("implicit_promotions")]
        public List<Promotion> implicito { get; set; }

        public object GetData()
        {
            var res = new List<Promotion>();

            if (this.bookable != null)
            {
                this.bookable.ForEach(x => x.promotionType = EPromotionType.bookable);
                res.AddRange(bookable);
            }
            if (this.inclusive != null)
            {
                this.inclusive.ForEach(x => x.promotionType = EPromotionType.inclusive);
                res.AddRange(inclusive);
            }
            if (this.implicito != null)
            {
                this.implicito.ForEach(x => x.promotionType = EPromotionType.implicito);
                res.AddRange(implicito);
            }

            return res;
        }
    }
}
