namespace Light.Easy.Cable.Domain.Request
{
    using System.Net.Http;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Domain.Security;

    public class OrderDocumentsRequest : CableBaseRequest
    {
        public OrderDocumentsRequest(OperationContext context)
        {
            var model = context.Model as OrderBase;
            this.Model = context.Model;
            this.Operation = context;
            this.Method = HttpMethod.Post;
            this.Url = $"/orderdocuments?vendorVpkn={model.order.Cable.vendorIdentification.VendorVpkn}";
        }
    }
}
