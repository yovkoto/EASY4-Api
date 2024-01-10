namespace Light.Easy.Domain.Shared.Models.CheckAvailability
{
    using System;
    using System.Collections.Generic;

    public class CheckAvailabilityRequest
    {
        public Address Address { get; set; }

        /// <summary>
        /// The brands which will be asced for check.
        /// </summary>
        public IEnumerable<string> Brands { get; set; }

        public Guid CorrelationId { get; set; }
    }
}
