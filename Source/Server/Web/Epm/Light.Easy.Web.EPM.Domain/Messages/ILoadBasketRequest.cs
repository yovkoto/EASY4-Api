namespace Light.Easy.Web.EPM.Domain.Messages
{
    using System;
    using Light.Easy.ContractSummary.Domain;

    public interface ILoadBasketRequest
    {
        Guid CorrelationId { get; set; }

        CsOrder Context { get; set; }
    }
}
