namespace Light.Easy.Dsl.Domain
{
    using System;

    public interface IAvailabilityDslRequest
    {
        string City { get; set; }

        string Zip { get; set; }

        string Street { get; set; }

        Guid CorrelationId { get; }
    }
}
