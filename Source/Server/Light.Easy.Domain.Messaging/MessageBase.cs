namespace Light.Easy.Domain.Messaging
{
    using System;

    public interface MessageBase
    {
        Guid OperationId { get; }

        string ContainerId { get; }

    }
}
