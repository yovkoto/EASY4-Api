namespace Light.Easy.Domain.Shared.Models.CheckAvailability
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class TivanoAvailabilityRequestSAGA
    {
        public Easy.Domain.Shared.Models.Address Address { get; set; }

        public Guid CorrelationId { get; set; }
    }
}
