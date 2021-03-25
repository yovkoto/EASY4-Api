namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model;

    public class PortfolioRequest : OteloBaseRequest
    {
        public EMarket market { get; set; }

        public PortfolioRequest(EMarket market)
        {
            this.market = market;
            this.url = $"/bookable-products?market={this.market}&channel={OteloBaseRequest.Channel}";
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
