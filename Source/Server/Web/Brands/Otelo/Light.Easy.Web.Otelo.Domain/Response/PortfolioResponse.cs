namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;

    public class PortfolioResponse : OteloBaseResponse, IApiAfterApply, IApiResponse<IEnumerable<TariffApi>>
    {
        [JsonProperty("bookable_tariffs")]
        public new IEnumerable<TariffApi> data { get; set; }

        public void ApplyAfter(IApiRequest request)
        {
            if (this.ok)
            {
                var market = ((PortfolioRequest)request).market;

                this.data.ToList().ForEach(x => x.market = market);
            }
        }

        //public void SetData(IEnumerable<Tariff> data) { this.bookableTariffs = data; }
    }

    public class BookableProductsResponse : OteloBaseResponse, IApiResponse<BookableProducts>
    {
        public new BookableProducts data { get; set; }
    }
}
