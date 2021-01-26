namespace Light.Easy.Products.Gateway.StateMachines.Schedule
{
    using System;

    public interface IStartScheduleRequest
    {
        Guid ScheduleId { get; }

        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
