namespace Light.Easy.Products.Gateway.StateMachines.Listener
{
    using System;

    public interface INotifyListener
    {
        Guid ListenerId { get; }
    }
}
