using Light.Easy.Domain.Security;
using System.Net.Http;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class MnpProvidersRequest : OteloBaseRequest
    {
        public MnpProvidersRequest(OperationContext context) : base(context)
        {
            this.Url = $"/mnp-info/providers?market=PUC&channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Get;
        }
    }
}
