using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Shared.Models
{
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
