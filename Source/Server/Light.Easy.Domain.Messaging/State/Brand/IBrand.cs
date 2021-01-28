namespace Light.Easy.Domain.Messaging.State.Brand
{
    using System;

    public interface IBrand
    {
        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
