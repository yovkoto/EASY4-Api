namespace Light.Easy.Shop.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.Domain.DTO;

    public interface IProductService : IReadWriteService<ShopProductDTO>
    {
        public Task<Product> GetByKeyRaw(int id);
    }
}
