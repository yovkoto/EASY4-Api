<<<<<<< HEAD
﻿using Light.Easy.Brand.Abstractions;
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
=======
﻿namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;

    public class PortfolioResponse : OteloBaseResponse, IApiAfterApply, IApiResponse<IEnumerable<TariffApi>>
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6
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
