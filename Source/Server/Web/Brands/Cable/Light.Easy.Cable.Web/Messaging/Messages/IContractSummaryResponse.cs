namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using System;
    using Light.Easy.Cable.Domain.Model;

    public interface IContractSummaryResponse
    {
        Guid CorrelationId { get; set; }

        ContractSummary ContractSummaryId { get; set; }
    }
}
