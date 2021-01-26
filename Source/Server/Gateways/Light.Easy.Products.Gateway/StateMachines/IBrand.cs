namespace Light.Easy.Products.Gateway.StateMachines
{
    using System;

    public interface IBrand
    {
        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
