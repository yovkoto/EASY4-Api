namespace Light.Easy.Domain.Shared.Models.CheckAvailability
{
    using System;
    using System.Collections.Generic;
    using System.Text;

     public class KabelAvailabilityRequestSAGA
    {
        public string AddressId { get; set; }
        public Guid CorrelationId { get; set; }
    }
}
