namespace Light.Easy.Domain.Messaging.Abstractions
{
    using System;


    public interface IStartScheduleRequest
    {
        Guid ScheduleId { get; }

        Guid RequestId { get; }

        Guid RequestListenerId { get; }
    }
}
