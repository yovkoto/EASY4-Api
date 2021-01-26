namespace Light.Easy.Products.Gateway.StateMachines
{
    using System;

    public interface IBrandRequestSended
    {
        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }
    }
}
