using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class PromotionsRequest : OteloBaseRequest
    {
        public PromotionsRequest(string market, string retailerId)
        {
            this.url = $"@apiBrand/available-promotions?market={market}&channel={OteloBaseRequest.Channel}&retailerId={retailerId}";
        }
    }
}
