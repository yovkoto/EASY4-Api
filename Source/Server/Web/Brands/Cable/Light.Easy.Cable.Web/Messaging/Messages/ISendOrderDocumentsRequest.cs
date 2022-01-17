namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System;

    public interface ISendOrderDocumentsRequest
    {
        Guid CorrelationId { get; set; }
        public string Error { get; set; }
        public Uri ResponseAddress { get; set; }
        public Guid OrderId { get; set; }
        OperationContextTyped<ProcessDTO> Context { get; set; } // maybe OrderBase
    }
}
