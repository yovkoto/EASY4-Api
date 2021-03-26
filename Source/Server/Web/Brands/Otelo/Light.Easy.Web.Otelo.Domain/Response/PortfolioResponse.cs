using Light.Easy.Brand.Abstractions;
using Light.Easy.Web.Otelo.Domain.Model;
using Light.Easy.Web.Otelo.Domain.Model.Customer;
using Light.Easy.Web.Otelo.Domain.Model.Store;
using Light.Easy.Web.Otelo.Domain.Request;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    //public class PortfolioResponse : OteloBaseResponse, IApiAfterApply, IApiResponse<IEnumerable<Product>>
    //{
    //    [JsonProperty("bookable_tariffs")]
    //    public new IEnumerable<Product> data { get; set; }

    //    public void ApplyAfter(IApiRequest request)
    //    {
    //        if (this.ok)
    //        {
    //            var market = ((PortfolioRequest)request).market;

    //            this.data.ToList().ForEach(x => x.market = market);
    //        }
    //    }

    //    //public void SetData(IEnumerable<Tariff> data) { this.bookableTariffs = data; }
    //}

    public class BookableProductsResponse : OteloBaseResponse, IApiResponse<BookableProducts>, IApiAfterApply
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
}
