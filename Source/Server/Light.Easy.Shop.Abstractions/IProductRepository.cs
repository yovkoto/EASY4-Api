namespace Light.Easy.Shop.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Shop.Domain;

    public interface IProductRepository : IReadWriteRepository<Product>
    {
    }
}
