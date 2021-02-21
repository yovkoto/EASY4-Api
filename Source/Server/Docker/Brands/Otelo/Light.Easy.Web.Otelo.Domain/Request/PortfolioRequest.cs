using Light.Easy.Brand.Domain;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class PortfolioRequest : OteloBaseRequest
    {
        public PortfolioRequest(string market) {
            this.url = $"@apiBrand/bookable-products?market={market}&channel={OteloBaseRequest.Channel}";

            this.successCodes.Add((int) HttpStatusCode.OK);
        }
    }
}
