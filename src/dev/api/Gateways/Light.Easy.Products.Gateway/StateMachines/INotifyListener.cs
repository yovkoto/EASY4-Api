namespace Light.Easy.Products.Gateway.StateMachines
{
    using System;

    public interface INotifyListener
    {
        Guid ListenerId { get; }
    }
}
