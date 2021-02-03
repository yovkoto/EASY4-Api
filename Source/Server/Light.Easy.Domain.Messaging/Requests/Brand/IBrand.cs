namespace Light.Easy.Domain.Messaging.Requests.Brand
{
    using System;

    public interface IBrand
    {
        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
