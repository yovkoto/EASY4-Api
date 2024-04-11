namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using System;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;

    public interface IContractSummaryRequest
    {
        Guid CorrelationId { get; set; }

        OperationContextTyped<ProcessDTO> OperationContext { get; set; }
    }
}
