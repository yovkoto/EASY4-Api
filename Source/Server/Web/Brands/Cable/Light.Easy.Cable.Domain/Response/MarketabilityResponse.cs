namespace Light.Easy.Cable.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.Domain.Model;

    public class MarketabilityResponse : CableBaseResponse, IApiResponse<Marketability>
    {
        Marketability IApiResponse<Marketability>.Data { get; set; }
    }
}
