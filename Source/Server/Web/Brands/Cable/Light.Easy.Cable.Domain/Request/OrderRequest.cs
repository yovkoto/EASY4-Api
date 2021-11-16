namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Domain.Security;
    using System.Net.Http;

    public class OrderRequest : CableBaseRequest
    {
        public OrderRequest(OperationContext context)
        {
            this.Model = context.Model;
            this.Operation = context;
            this.Method = HttpMethod.Post;
            this.Url = "/orderdocuments?vendorVpkn=@vendor";
        }
    }
}
