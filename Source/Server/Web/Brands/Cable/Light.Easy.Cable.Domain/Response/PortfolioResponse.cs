namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Response;

    public class PortfolioResponse : CableBaseResponse, IApiResponse<PortfolioRoot>
    {
        PortfolioRoot IApiResponse<PortfolioRoot>.Data { get; set; }
    }
    public class PortfolioApiResponse : CableBaseResponse, IApiResponse<ApiPortfolio>
    {
        ApiPortfolio IApiResponse<ApiPortfolio>.Data { get; set; }
    }
}
