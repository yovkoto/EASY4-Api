namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System;

    public interface ISendOrderDocumentsRequest
    {
        Guid CorrelationId { get; set; }

        OperationContextTyped<ProcessDTO> Context { get; set; } // maybe OrderBase
    }
}
