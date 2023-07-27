namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;

    public class AvailablePromotions : BaseModelContext<object>, IContainsError
    {
        [JsonProperty("bookable_promotions")]
        public List<Promotion> BoockablePromotions { get; set; }
    }
}
