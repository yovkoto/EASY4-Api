namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System;

    public interface IOrderStartRequestMessage
    {
        OperationContextTyped<ProcessDTO> OperationContext { get; }

        Guid CorrelationId { get; set; }
        string Error { get; set; }
    }

}
