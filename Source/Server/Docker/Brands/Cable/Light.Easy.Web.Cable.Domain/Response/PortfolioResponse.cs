namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Cable.Domain.Model;
    using Light.Easy.Web.Cable.Domain.Response;

    public class PortfolioResponse : CableBaseResponse, IApiResponse<PortfolioRoot>
    {
        public PortfolioRoot data { get; set; }
    }
}
