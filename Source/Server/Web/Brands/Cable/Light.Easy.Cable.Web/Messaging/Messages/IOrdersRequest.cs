namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;

    public interface IOrdersRequest : ICableBaseMessage
    {
        public string Error { get; set; }

        OperationContextTyped<ProcessDTO> OperationContext { get; set; }

        public string AuthToken { get; internal set; }

    }
}
