using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.State
{
    public interface IRequestExpired
    {
        Guid ScheduleId { get; }

        Guid RequestId { get; }

        Guid RequestListenerId { get; }
    }
}
