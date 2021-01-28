namespace Light.Easy.Domain.Messaging.State.Schedule
{
    using System;

    public interface IStartScheduleRequest
    {
        Guid ScheduleId { get; }

        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
