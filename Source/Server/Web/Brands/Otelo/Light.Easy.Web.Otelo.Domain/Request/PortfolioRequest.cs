namespace Light.Easy.Web.Otelo.Domain.Request
{
<<<<<<< HEAD
    //public class PortfolioRequest : OteloBaseRequest
    //{
    //    public EMarket market { get; set; }

    //    public PortfolioRequest(OperationContext context) {
    //        var model = context.model as Portfolio;
    //        this.market = market;
    //        this.url = $"/bookable-products?market={model.market}&retailerId={context.principal.VoId}&channel={OteloBaseRequest.Channel}";
    //    }
    //}
=======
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
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6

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
