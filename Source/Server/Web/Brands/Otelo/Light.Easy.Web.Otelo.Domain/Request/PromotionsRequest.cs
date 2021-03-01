using Light.Easy.Domain.Abstractions;
using Light.Easy.Domain.Shared.Error;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using static Light.Easy.Domain.Common.Constants;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class PromotionsRequest : OteloBaseRequest, ICacheable
    {
        string retailerId;

        public PromotionsRequest(string market, string retailerId)
        {
            this.retailerId = retailerId;

            this.url = $"/bookable-products/available-promotions?market={market}&channel={OteloBaseRequest.Channel}&retailerId={this.retailerId}";
        }

        public string key {
            get {
                if (string.IsNullOrEmpty(this.retailerId))
                    throw new EasyException(ErrorCodes.Brand.RetailerIdMissing);

                return $"{BrandKeys.Otelo}:promotions:{this.retailerId}";
            }
        }
    }
}
