using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.State
{
    public interface IResponseReceived
    {
        Guid RequestId { get; }

        Guid RequestListenerId { get; }

        string IsSucceeded { get; }
    }
}
