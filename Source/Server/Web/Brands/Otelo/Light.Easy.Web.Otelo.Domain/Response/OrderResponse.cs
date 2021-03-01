using Light.Easy.Brand.Abstractions;
using Light.Easy.Web.Otelo.Domain.Model.Booking;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class OrderResponse : OteloBaseResponse, IApiResponse<OrderConfirmed>
    {
        public OrderConfirmed data { get; set; }
    }

    public class OrderInitiateResponse : OteloBaseResponse, IApiResponse<OrderInitiateProcess>
    {
        public OrderInitiateProcess data { get; set; }
    }

    public class OrderDocumentsResponse : OteloBaseResponse, IApiResponse<OrderInitiateProcess>
    {
        public OrderInitiateProcess data { get; set; }
    }
}
