namespace Light.Easy.Cable.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.Domain.Model;

    public class MnpApiResponse : CableBaseResponse, IApiResponse<ApiMnpC>
    {
        ApiMnpC IApiResponse<ApiMnpC>.Data { get; set; }
    }
}
