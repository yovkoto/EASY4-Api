namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using System.Net.Http;

    public class MnpProvidersRequest : OteloBaseRequest
    {
        public MnpProvidersRequest(OperationContext context)
            : base(context)
        {
            this.Url = $"/mnp-info/providers?market=PUC&channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Get;
        }
    }
}
