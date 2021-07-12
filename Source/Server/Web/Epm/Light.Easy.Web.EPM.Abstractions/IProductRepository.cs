namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System.Threading.Tasks;

    public interface IProductRepository : IReadRepository<Product, int>
    {
        Task Add(Product entity);

        Task Update(Product entity);

        Task Remove(Product entity);
    }
}
