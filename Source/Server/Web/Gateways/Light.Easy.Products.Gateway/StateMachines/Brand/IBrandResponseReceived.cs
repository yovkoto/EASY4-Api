namespace Light.Easy.Products.Gateway.StateMachines.Brand
{
    using Light.Easy.Domain.Data.DTO;

    public interface IBrandResponseReceived : IBrand
    {
        BrandDTO Brand { get; }
    }
}
