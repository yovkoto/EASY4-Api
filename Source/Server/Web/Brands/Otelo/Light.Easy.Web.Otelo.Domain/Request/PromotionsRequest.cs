namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Otelo.Domain.Model;
    using static Light.Easy.Domain.Common.Constants;

    public class PromotionsRequest : OteloBaseRequest 
    {
        string retailerId;

        public PromotionsRequest(OperationContext context) : base(context)
        {
            var portfolio = context.model as Portfolio;
            this.retailerId = context.principal.VoId;
            this.url = $"/bookable-products/available-promotions?market={portfolio.market}&channel={OteloBaseRequest.Channel}&retailerId={this.retailerId}";
        }
    }
}
