namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Cable.Domain.Model;
    using System;

    public interface IContractSummaryResponse
    {
        Guid CorrelationId { get; set; }

        ContractSummary ContractSummaryId { get; set; }
    }
}
