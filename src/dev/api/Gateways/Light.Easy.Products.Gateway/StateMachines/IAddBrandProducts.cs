namespace Light.Easy.Products.Gateway.StateMachines
{
    using Light.Easy.Domain.Data.DTO;
    //using Light.Easy.Domain.Data.DTO;
    using System;

    public interface IAddBrandProducts
    {
        Guid ProductsId { get; }

        DateTime Timestamp { get; }

        BrandDTO BrandProducts { get; }
    }
}
