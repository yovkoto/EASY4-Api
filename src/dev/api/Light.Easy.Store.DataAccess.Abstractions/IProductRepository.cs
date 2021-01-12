namespace Light.Easy.Store.DataAccess.Abstractions
{
    using Light.Easy.Core.DataAccess.Abstractions;
    using Light.Easy.Store.Domain;

    public interface IProductRepository : IReadRepository<Product, int>
    {
    }
}
