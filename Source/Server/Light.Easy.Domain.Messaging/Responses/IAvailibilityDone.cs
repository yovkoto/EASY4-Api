namespace Light.Easy.Domain.Messaging.Responses
{
    using System;
    using System.Collections.Generic;

    public class DslAvailabilityModel
    {
        public string[] ConnectionTypes { get; set; }
    }

    public class AvailabilityProduct
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public DslAvailabilityModel DslAvailabilityModel { get; set; }
    }

    public class AvailabilityBrand
    {
        public AvailabilityBrand()
        {
            this.Products = new List<AvailabilityProduct>();
        }

        public List<AvailabilityProduct> Products { get; set; }
    }

    public interface IAvailibilityDone
    {
        Guid CorrelationId { get; }

        AvailabilityBrand Data { get; }
    }
}
