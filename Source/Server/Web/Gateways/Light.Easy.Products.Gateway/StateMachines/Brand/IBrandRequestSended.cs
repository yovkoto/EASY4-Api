namespace Light.Easy.Products.Gateway.StateMachines.Brand
{
    using System;

    public interface IBrandRequestSended
    {
        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
