namespace Light.Easy.Web.Store.Consumers.Schedule
{
    using System;

    public interface IStartScheduleRequest
    {
        Guid ScheduleId { get; }

        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
