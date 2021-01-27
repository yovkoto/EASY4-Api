namespace Light.Easy.Domain.Messaging.Abstractions
{
    using System;

    public interface INotifyListener
    {
        Guid ListenerId { get; }
    }
}
