using System;

namespace Light.Easy.Domain.Messaging.Requests
{
    public interface IRequestBase  
    {
        string RequestId { get; }

        Guid ListenerId { get; } 
    }

    public interface IResponseBase {
        string RequestId { get; }

        Guid ListenerId { get; }
    }
}
