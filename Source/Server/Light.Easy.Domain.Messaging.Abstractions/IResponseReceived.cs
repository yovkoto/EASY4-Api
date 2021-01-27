namespace Light.Easy.Domain.Messaging.Abstractions
{
    using System;

    public interface IResponseReceived
    {
        Guid RequestId { get; }

        Guid RequestListenerId { get; }

        string IsSucceeded { get; }
    }
}
