namespace Light.Easy.Osf.Domain.ContractSummaryModels
{
    using System;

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

        public string activationType { get; set; }
    }
}
