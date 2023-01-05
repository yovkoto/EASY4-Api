namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Domain.Security;

    public class MarketabilityRequest : CableBaseRequest
    {
        public MarketabilityRequest(OperationContext context)
        {
            var model = context.Model as MarketabilityRequestContext;
            this.Operation = context;
            this.Url = $"/marketability/{model.AddressId}";

        }
    }

    public class MarketabilityRequestContext
    {
        public string AddressId { get; set; }
    }
}
