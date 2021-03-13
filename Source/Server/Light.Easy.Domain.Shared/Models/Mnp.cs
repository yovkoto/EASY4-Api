namespace Light.Easy.Domain.Shared.Models
{
    using System;

    /// <summary>
    /// Mobile number portation
    /// </summary>
    public class Mnp
    {
        public bool differentCustomer { get; set; }

        public DateTime? cancellationDate { get; set; }

        public DateTime? contractEndDate { get; set; }
    }
}
