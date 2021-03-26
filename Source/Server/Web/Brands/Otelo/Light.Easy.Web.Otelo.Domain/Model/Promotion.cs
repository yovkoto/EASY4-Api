<<<<<<< HEAD
﻿using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Security;
using Light.Easy.Domain.Services.Mapping;
using Light.Easy.Domain.Shared.Models.Base;
using Light.Easy.Web.Otelo.Domain.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Light.Easy.Web.Otelo.Domain.Model
=======
﻿namespace Light.Easy.Web.Otelo.Domain.Model
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Enums;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Collections.Generic;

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

        [JsonProperty("criteria_tariff_option_ids")]
        public IEnumerable<string> criteriaTariffOptions { get; set; }

        [JsonProperty("criteria_hardware_classes")]
        public IEnumerable<string> criteriaHardware { get; set; }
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
