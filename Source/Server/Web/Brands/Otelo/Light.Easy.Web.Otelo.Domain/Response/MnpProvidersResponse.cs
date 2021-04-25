using Light.Easy.Brand.Abstractions;
using Light.Easy.Web.Otelo.Domain.Model;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class MnpProvidersResponse : OteloBaseResponse, IApiResponse<MnpProviders>
    {
        public new MnpProviders Data { get; set; }
    }
}
