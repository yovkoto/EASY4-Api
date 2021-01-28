namespace Light.Easy.Domain.Messaging.State.Listener
{
    using System;

    public interface INotifyListener
    {
        Guid ListenerId { get; }
    }
}
