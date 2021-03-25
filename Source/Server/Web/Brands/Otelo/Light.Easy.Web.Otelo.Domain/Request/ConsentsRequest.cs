namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class ConsentsRequest : OteloBaseRequest
    {
        public ConsentsRequest(OperationContext operation) : base(operation)
        {
            this.url = $"/consents/?channel={OteloBaseRequest.Channel}";// &retailerId={operation.principal.VoId}";
            this.method = System.Net.Http.HttpMethod.Get;
        }
    }
}
