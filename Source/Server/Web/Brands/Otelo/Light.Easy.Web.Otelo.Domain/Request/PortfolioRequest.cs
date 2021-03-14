using Light.Easy.Brand.Domain;
using Light.Easy.Domain.Security;
using Light.Easy.Web.Otelo.Domain.Model;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class PortfolioRequest : OteloBaseRequest
    {
        public PortfolioRequest(string market) {
            this.url = $"/bookable-products?market={market}&channel={OteloBaseRequest.Channel}";
        }
    }

    public class BookableProductsRequest : OteloBaseRequest
    {
        public BookableProductsRequest(OperationContext context) : base(context)
        {
            var portfolio = context.model as Portfolio;
            this.url = $"/bookable-products?channel={OteloBaseRequest.Channel}&market={portfolio.market}&retailerId={context.principal.VoId}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = false;
        }
    }
}
