namespace Light.Easy.Products.Gateway.StateMachines.Schedule
{
    using System;

    public interface IEndScheduleRequest
    {
        Guid ScheduleId { get; }

        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
