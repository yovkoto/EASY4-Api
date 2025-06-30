namespace Light.Easy.Web.EPM.Domain.Messages
{
    using Light.Easy.ContractSummary.Domain;
    using System;

    public interface ILoadBasketRequest
    {
        Guid CorrelationId { get; set; }

        CsOrder Context { get; set; }
    }
}
