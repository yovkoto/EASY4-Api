namespace Light.Easy.Domain.Messaging.State
{
    using System;

    public interface IBrand
    {
        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
