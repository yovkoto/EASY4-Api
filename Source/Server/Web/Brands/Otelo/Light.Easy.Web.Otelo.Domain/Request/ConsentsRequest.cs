namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class ConsentsRequest : OteloBaseRequest
    {
        public ConsentsRequest(OperationContext operation) : base(operation)
        {
            this.Url = $"/consents/?channel={OteloBaseRequest.Channel}";// &retailerId={operation.principal.VoId}";
            this.Method = System.Net.Http.HttpMethod.Get;
        }
    }
}
