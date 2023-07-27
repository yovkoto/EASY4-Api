namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Domain.Security;

    public class OrderStateRequest : CableBaseRequest
    {
        public OrderStateRequest(OperationContext context)
        {
            var model = context.Model as OrderStateModel;
            this.Operation = context;
            this.Url = $"/orderstate/{model.orderId}?vendorVpkn={model.vendorVpkn}";
        }
    }
}
