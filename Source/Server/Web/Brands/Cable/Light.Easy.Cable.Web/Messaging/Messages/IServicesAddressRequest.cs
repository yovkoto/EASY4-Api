namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Domain.Security;

    public interface IServicesAddressRequest : ICableBaseMessage
    {
        OperationContextTyped<Easy.Domain.Shared.Models.Address> OperationContext { get; set; }
    }
}
