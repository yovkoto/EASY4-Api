namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using System;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;

    public interface IOrderStartRequestMessage : ICableBaseMessage
    {
        Guid? RequestId { get; }

        OperationContextTyped<ProcessDTO> OperationContext { get; }
    }
}
