namespace Light.Easy.Shop.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.Domain.DTO;
    using System.Threading.Tasks;

    public interface IProductService : IReadWriteService<ShopProductDTO>
    {
        public Task<Product> GetByKeyRaw(int id);
    }
}
