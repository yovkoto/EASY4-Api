namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class AvailablePromotions : BaseModelContext<object>, IContainsError
    {
        [JsonProperty("bookable_promotions")]
        public List<Promotion> BoockablePromotions { get; set; }
    }
}
