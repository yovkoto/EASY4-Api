namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Otelo.Domain.Model;
    using static Light.Easy.Domain.Common.Constants;

    public class PromotionsRequest : OteloBaseRequest, ICacheable
    {
        private string retailerId;

        public PromotionsRequest(OperationContext context)
            : base(context)
        {
            var portfolio = context.Model as Portfolio;
            this.retailerId = context.Principal.VoId;
            this.Url = $"/bookable-products/available-promotions?market={portfolio.Market}&channel={OteloBaseRequest.Channel}&retailerId={this.retailerId}";
            if (portfolio.PromoCode != null)
            {
                this.Url = this.Url + $"&promoCode={portfolio.PromoCode}";
            }
        }

        public string Key
        {
            get
            {
                if (string.IsNullOrEmpty(this.retailerId))
                {
                    throw new EasyException(ErrorCodes.Brand.RetailerIdMissing);
                }

                return $"{BrandKeys.Otelo}:promotions:{this.retailerId}";
            }
        }
    }
}
