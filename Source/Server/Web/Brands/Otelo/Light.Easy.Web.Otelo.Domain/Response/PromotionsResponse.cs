using Light.Easy.Brand.Abstractions;
using Light.Easy.Web.Otelo.Domain.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class PromotionsResponse : OteloBaseResponse, IApiResponse<PromotionList>
    {
        public new PromotionList data { get; set; }
    }
}
