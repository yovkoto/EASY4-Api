namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;
    using System;

    /// <summary>
    /// Mobile number portation
    /// </summary>
    public class Mnp
    {
        public bool differentCustomer { get; set; }

        public DateTime? cancellationDate { get; set; }

        public DateTime? contractEndDate { get; set; }

        public EPortingDateType portingDateType { get; set; }
    }
}
