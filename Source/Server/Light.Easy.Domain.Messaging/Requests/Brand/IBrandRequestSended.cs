namespace Light.Easy.Domain.Messaging.Requests.Brand
{
    using System;

    public interface IBrandRequestSended
    {
        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
