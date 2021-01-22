namespace Light.Easy.Products.Gateway.StateMachines
{
    using System;

    public interface IBrandResponseReceived
    {
        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }

        bool IsSucceeded { get; }
    }
}
