namespace Light.Easy.Web.Otelo.Domain.Request
{

    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model;

    public class BookableProductsRequest : OteloBaseRequest
    {
        public EMarket market { get; set; }

        public BookableProductsRequest(OperationContext context) : base(context)
        {
            var portfolio = context.model as Portfolio;
            this.market = portfolio.market;
            this.url = $"/bookable-products?channel={OteloBaseRequest.Channel}&market={this.market}&retailerId={context.principal.VoId}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = false;
        }
    }
}
