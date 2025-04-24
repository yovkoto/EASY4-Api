namespace Light.Easy.Domain.Messaging.Abstractions
{
    using System;

    public interface IRequestExpired
    {
        Guid CorrelationId { get; }
    }
}
