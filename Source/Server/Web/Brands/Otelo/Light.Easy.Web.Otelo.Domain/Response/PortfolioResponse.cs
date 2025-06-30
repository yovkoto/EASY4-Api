namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Request;
    using System.Linq;

    public class PortfolioResponse : OteloBaseResponse, IApiAfterApply, IApiResponse<BookableProducts>
    {
        public new BookableProducts Data { get; set; }

        public void ApplyAfter(IApiRequest request)
        {
            if (this.Ok)
            {
                var market = ((BookableProductsRequest)request).market;

                this.Data.Tariffs.ToList().ForEach(x =>
                {
                    x.Market = market;
                    x.BusinessCase = Easy.Domain.Common.Enums.EBusinessCase.bnt;
                });
            }
        }
    }

    public class BookableProductsResponse : OteloBaseResponse, IApiResponse<BookableProducts>
    {
        public new BookableProducts Data { get; set; }
    }
}
