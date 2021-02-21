using Light.Easy.Web.Otelo.Domain.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class PortfolioResponse
    {
        [JsonProperty("bookable_promotions")]
        public IEnumerable<Promotion> bookablePromotions { get; set; }
    }
}
