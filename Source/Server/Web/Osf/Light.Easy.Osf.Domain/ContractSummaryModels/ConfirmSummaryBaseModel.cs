namespace Light.Easy.Osf.Domain.ContractSummaryModels
{
    using System;

    public abstract class ConfirmSummaryBaseModel
    {
        public Guid ProcessId { get; set; }

        public string ContractSummaryId { get; set; }
    }
}
