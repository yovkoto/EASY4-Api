namespace Light.Easy.Cable.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public class OrderStateResponse : CableBaseResponse, IApiResponse<OrderStateResponseRaw>
    {
        OrderStateResponseRaw IApiResponse<OrderStateResponseRaw>.Data { get; set; }
    }
}
