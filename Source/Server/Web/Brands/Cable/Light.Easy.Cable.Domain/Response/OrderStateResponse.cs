namespace Light.Easy.Cable.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.Domain.Model;

    public class OrderStateResponse : CableBaseResponse, IApiResponse<OrderStateResponseRaw>
    {
        OrderStateResponseRaw IApiResponse<OrderStateResponseRaw>.Data { get; set; }
    }
}
