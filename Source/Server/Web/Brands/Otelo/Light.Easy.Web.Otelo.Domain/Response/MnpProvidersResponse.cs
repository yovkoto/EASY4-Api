namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model;

    public class MnpProvidersResponse : OteloBaseResponse, IApiResponse<MnpProviders>
    {
        public new MnpProviders Data { get; set; }
    }
}
