namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model;

    public class BookableProductsRequest : OteloBaseRequest
    {
        public EMarket market { get; set; }

        public BookableProductsRequest(OperationContext context)
            : base(context)
        {
            var portfolio = context.Model as Portfolio;
            this.market = portfolio.Market;
            this.Url = $"/bookable-products?channel={OteloBaseRequest.Channel}&market={this.market}&retailerId={context.Principal.VoId}";
            this.Method = System.Net.Http.HttpMethod.Get;
            this.AuthRequired = false;
        }
    }
}
