using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.Abstractions
{
    public interface IRequestSended
    {
        Guid RequestId { get; }

        Guid RequestListenerId { get; }
    }
}
