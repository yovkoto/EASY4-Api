using System;
using Light.Easy.ContractSummary.Domain;

namespace Light.Easy.Web.EPM.Domain.Messages
{
    public interface ILoadBasketRequest
    {
        Guid CorrelationId { get; set; }
        CsOrder Context { get; set; }
    }
}
