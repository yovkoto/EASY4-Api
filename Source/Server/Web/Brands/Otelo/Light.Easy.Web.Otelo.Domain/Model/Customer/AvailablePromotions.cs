using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    public class AvailablePromotions : BaseModel<object>, IContainsError
    {
        [JsonProperty("bookable_promotions")]
        public List<Promotion> boockablePromotions { get; set; }
    }
}
