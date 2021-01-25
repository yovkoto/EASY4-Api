using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.Abstractions
{
    public interface IExipireRequestInListener
    {
        Guid ScheduleId { get; }

        Guid RequestId { get; }

        Guid RequestListenerId { get; }
    }
}
