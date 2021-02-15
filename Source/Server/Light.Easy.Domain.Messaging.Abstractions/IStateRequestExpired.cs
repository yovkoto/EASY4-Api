namespace Light.Easy.Domain.Messaging.Abstractions
{
    using System;

    public interface IStateRequestExpired
    {
        Guid ListenerId { get; }

        Guid ExpirationTokenId { get; }
    }
}
