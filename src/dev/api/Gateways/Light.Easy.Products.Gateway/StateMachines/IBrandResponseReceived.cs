namespace Light.Easy.Products.Gateway.StateMachines
{
    using Light.Easy.Domain.Data.DTO;
    using System;

    public interface IBrandResponseReceived
    {
        Guid BrandRequestId { get; }

        Guid BrandRequestListenerId { get; }

        BrandDTO Brand { get; }
    }
}
