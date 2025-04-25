namespace Light.Easy.Domain.Messaging.Abstractions
{
    using System;

    public interface IStateRequestExpired
    {
        Guid CorrelationId { get; set; }
    }
}
