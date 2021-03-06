namespace Light.Easy.Brand.Abstractions
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using System.Threading.Tasks;

    public interface IBrandContainerService
    {
        Task<BrandDTO> GetPortfolioAsync(OperationContext context);
    }
}
