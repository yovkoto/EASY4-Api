namespace Light.Easy.Products.Gateway.StateMachines.Brand
{
    using System;

    public interface IBrand
    {
        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
