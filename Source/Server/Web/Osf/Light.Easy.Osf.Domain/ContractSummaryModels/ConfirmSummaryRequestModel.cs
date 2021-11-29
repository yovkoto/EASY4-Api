using System;
using System.Collections.Generic;

namespace Light.Easy.Osf.Domain.ContractSummaryModels
{
    public class ConfirmSummaryRequestModel
    {
        public Guid ProcessId { get; set; }

        public string ContractSummaryId { get; set; }
        
        public List<ConfirmSummaryOrder> Orders { get; set; }
    }

    public class ConfirmSummaryOrder
    {
        public Guid OrderId { get; set; }

        /// <summary>
        /// vf - cs.mobile
        /// cable - cable
        /// dsl - fixedNet
        /// </summary>
        public string BrandId { get; set; }

        public string OrderNumber { get; set; }
    }
}
