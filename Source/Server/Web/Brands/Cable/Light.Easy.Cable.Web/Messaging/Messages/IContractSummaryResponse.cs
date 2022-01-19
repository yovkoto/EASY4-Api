namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Cable.Domain.Model;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public interface IContractSummaryResponse
    {
        Guid CorrelationId { get; set; }

        ContractSummary ContractSummaryId { get; set; }
    }
}
