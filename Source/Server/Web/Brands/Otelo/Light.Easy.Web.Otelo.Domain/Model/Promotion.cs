using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Security;
using Light.Easy.Domain.Shared.Models.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model
{
    public class Promotion
    {
        [JsonProperty("promotion_id")]
        public int promotionId { get; set; }

        public string name { get; set; }

        /// <summary>
        /// e.g. registerMemeber
        /// </summary>
        public string context { get; set; }

        [JsonProperty("criteria_tariff_identifiers")]
        public IEnumerable<string> criteriaTariffIdentifiers { get; set; }

        [JsonProperty("criteria_tariff_option_ids")]
        public IEnumerable<string> criteriaTariffOptions { get; set; }

        [JsonProperty("criteria_hardware_classes")]
        public IEnumerable<string> criteriaHardware { get; set; }
    }

    public class PromotionList : OperationResponse, IContainsError, IEasyCompatible
    {
        [JsonProperty("bookable_promotions")]
        public List<Promotion> data { get; set; }

        public object GetData() {
            return this.data;
        }
    }
}
