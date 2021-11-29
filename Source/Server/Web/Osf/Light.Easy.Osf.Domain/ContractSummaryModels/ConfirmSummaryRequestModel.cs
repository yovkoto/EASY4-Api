namespace Light.Easy.Osf.Domain.ContractSummaryModels
{
    using System.Collections.Generic;

    public class ConfirmSummaryRequestModel : ConfirmSummaryBaseModel
    {
        public List<ConfirmSummaryOrder> Orders { get; set; }
    }
}
