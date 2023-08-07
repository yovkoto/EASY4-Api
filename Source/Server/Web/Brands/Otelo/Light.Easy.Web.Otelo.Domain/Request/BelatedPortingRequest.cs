namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class BelatedPortingRequest : OteloBaseRequest
    {
        public BelatedPortingRequest(OperationContext operation)
            : base(operation)
        {
            this.Url = $"/product-order/initiate?channel={OteloBaseRequest.Channel}"; // &retailerId={operation.principal.VoId}";
            this.Method = System.Net.Http.HttpMethod.Post;
        }
    }
}
