namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System;

    public interface IOrderStartRequestMessage : ICableBaseMessage
    {
        Guid? RequestId { get; }

        OperationContextTyped<ProcessDTO> OperationContext { get; }

        string Error { get; set; }
    }
}
