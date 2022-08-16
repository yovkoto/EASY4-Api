namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class MarketabilityRequest : CableBaseRequest
    {
        public MarketabilityRequest(OperationContext context)
        {
            var model = context.Model as Light.Easy.Cable.Domain.Model.Address;
            this.Operation = context;
            this.Url = $"/marketability/{model.addressId}";

        }
    }
}
