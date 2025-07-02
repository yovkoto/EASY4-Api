namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System;

    public interface IContractSummaryRequest
    {
        Guid CorrelationId { get; set; }

        OperationContextTyped<ProcessDTO> OperationContext { get; set; }
    }
}
