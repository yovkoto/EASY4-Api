namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Domain.Security;
    using System.Net.Http;

    public class OrderRequest : CableBaseRequest
    {
        public OrderRequest(OperationContext context)
        {
            var model = context.Model as Easy.Domain.Shared.Models.Address;
            this.Operation = context;
            this.Method = HttpMethod.Post;
            this.Url = $"/orders";
        }
    }
}
