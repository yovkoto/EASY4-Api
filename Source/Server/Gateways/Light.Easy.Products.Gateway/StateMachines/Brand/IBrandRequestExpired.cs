namespace Light.Easy.Products.Gateway.StateMachines.Brand
{
    using System;

    public interface IBrandRequestExpired
    {
        Guid ScheduleId { get; }

        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
