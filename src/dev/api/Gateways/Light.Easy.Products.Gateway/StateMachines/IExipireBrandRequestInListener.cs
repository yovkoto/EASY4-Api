namespace Light.Easy.Products.Gateway.StateMachines
{
    using System;

    public interface IExipireBrandRequestInListener
    {
        Guid ScheduleId { get; }

        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
