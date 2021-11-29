using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Osf.Domain.Common
{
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
