namespace Light.Easy.Domain.Messaging
{
    using System;

    public interface IMessageBase
    {
        Guid OperationId { get; }

        string ContainerId { get; }
    }
}
