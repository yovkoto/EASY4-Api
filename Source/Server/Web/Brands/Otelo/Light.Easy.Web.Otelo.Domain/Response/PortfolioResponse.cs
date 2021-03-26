namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Model.Store;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;

    public class PortfolioResponse : OteloBaseResponse, IApiAfterApply, IApiResponse<BookableProducts>
    {
        public new BookableProducts data { get; set; }

        public void ApplyAfter(IApiRequest request)
        {
            if (this.ok)
            {
                var market = ((BookableProductsRequest)request).market;

                this.data.tariffs.ToList().ForEach(x => {
                    x.market = market;
                    x.businessCase = Easy.Domain.Common.Enums.EBusinessCase.bnt;
                });
            }
        }
    }

    public class BookableProductsResponse : OteloBaseResponse, IApiResponse<BookableProducts>
    {
        public new BookableProducts data { get; set; }
    }
}
