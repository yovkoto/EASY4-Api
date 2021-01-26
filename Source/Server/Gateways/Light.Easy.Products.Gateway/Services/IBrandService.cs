namespace Light.Easy.Products.Gateway.Services
{
    using Light.Easy.Domain.Data.DTO;
    using Refit;
    using System.Threading.Tasks;

    public interface IBrandService
    {
        [Get("/brand/single/{name}")]
        Task<BrandDTO> GetBrand(string name);
    }
}
