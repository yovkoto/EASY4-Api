namespace Light.Easy.Domain.Messaging.Abstractions
{
    using System;

    public interface IRequestSended
    {
        Guid RequestId { get; }

        Guid RequestListenerId { get; }
    }
}
