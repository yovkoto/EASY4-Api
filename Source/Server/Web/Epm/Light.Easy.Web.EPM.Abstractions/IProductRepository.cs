namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Core.Cache.DataAccess.Abstractions;
    using Light.Easy.Domain.Data;

    public interface IProductRepository : IReadWriteRepository<Product>
    {
    }
}
