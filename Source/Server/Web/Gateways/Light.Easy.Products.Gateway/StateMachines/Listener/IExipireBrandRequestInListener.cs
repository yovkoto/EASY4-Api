namespace Light.Easy.Products.Gateway.StateMachines.Listener
{
    using Light.Easy.Products.Gateway.StateMachines.Brand;
    using System;

    public interface IExipireBrandRequestInListener : IBrand
    {
        Guid ScheduleId { get; }
    }
}
