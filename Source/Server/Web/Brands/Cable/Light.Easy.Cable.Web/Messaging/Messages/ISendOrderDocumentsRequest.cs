namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System;

    public interface ISendOrderDocumentsRequest : ICableBaseMessage
    {
        public string Error { get; set; }

        OperationContextTyped<ProcessDTO> Context { get; set; }
    }
}
