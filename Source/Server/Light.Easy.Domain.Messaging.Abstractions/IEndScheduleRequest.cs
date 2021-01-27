namespace Light.Easy.Domain.Messaging.Abstractions
{
    using System;

    public interface IEndScheduleRequest
    {
        Guid ScheduleId { get; }

        Guid RequestId { get; }

        Guid RequestListenerId { get; }
    }
}
