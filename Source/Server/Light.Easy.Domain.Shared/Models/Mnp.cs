namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;
    using System;

    /// <summary>
    /// Mobile number portation
    /// </summary>
    public class Mnp
    {
        public bool DifferentCustomer { get; set; }

        public DateTime? CancellationDate { get; set; }

        public DateTime? ContractEndDate { get; set; }

        public EPortingDateType PortingDateType { get; set; }
    }
}
