namespace Light.Easy.Osf.Domain.Messages
{
    using Light.Easy.Domain.Security;

    public interface IMakeOrderRequest
    {
        public OperationContext Context { get; set; }
    }
}
