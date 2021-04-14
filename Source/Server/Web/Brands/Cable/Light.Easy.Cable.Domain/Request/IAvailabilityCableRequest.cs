namespace Light.Easy.Cable.Domain.Request
{
    using System;

    public interface IAvailabilityCableRequest
    {
        string City { get; set; }

        string Zip { get; set; }

        string Street { get; set; }

        Guid CorrelationId { get; }
    }
}
