namespace Light.Easy.Domain.Shared.Models.CheckAvailability
{
    using System;

    public class CheckAvailabilityRequest
    {
        public Address Address { get; set; }

        public Guid CorrelationId { get; set; }
    }
}
