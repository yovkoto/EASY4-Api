using Light.Easy.Brand.Abstractions;
using Light.Easy.Web.Otelo.Domain.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class PromotionsResponse : OteloBaseResponse, IApiResponse<IEnumerable<Promotion>>
    {
        [JsonProperty("bookable_promotions")]
        public IEnumerable<Promotion> data {get;set;}

        //public void SetData(IEnumerable<Promotion> data) { this.bookablePromotions = data; }
    }
}
