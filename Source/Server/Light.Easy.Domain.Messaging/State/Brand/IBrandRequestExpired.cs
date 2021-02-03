namespace Light.Easy.Domain.Messaging.State.Brand
{
    using System;

    public interface IBrandRequestExpired
    {
        Guid ScheduleId { get; }

        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
