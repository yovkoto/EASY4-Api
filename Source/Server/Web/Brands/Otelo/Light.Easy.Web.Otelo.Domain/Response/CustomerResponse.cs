using Light.Easy.Brand.Abstractions;
using Light.Easy.Brand.Domain;
using Light.Easy.Web.Otelo.Domain.Model.Customer;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class CustomerResponse : OteloBaseResponse, IApiResponse<Model.Customer.Customer>
    {
        Model.Customer.Customer IApiResponse<Model.Customer.Customer>.data { get; set; }
    }

    public class CustomerAvailablePromotionsResponse : OteloBaseResponse, IApiResponse<Model.Customer.AvailablePromotions>
    {
        Model.Customer.AvailablePromotions IApiResponse<Model.Customer.AvailablePromotions>.data { get; set; }
    }

    public class CustomerBookedProductResponse : OteloBaseResponse, IApiResponse<BookedProduct>
    {
        BookedProduct IApiResponse<BookedProduct>.data { get; set; }
    }
}
