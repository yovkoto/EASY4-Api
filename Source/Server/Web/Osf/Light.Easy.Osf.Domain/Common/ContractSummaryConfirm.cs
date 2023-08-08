namespace Light.Easy.Osf.Domain.Common
{
    using System;
    using System.Collections.Generic;

    public class ContractSummaryConfirm
    {
        public Guid processId { get; set; }

        public List<ContractSummaryOrder> orders { get; set; }
    }

    public class ContractSummaryOrder
    {
        public Guid orderId { get; set; }

        public string orderNumber { get; set; }
    }
}
