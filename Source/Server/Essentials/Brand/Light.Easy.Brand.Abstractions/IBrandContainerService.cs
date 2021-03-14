namespace Light.Easy.Brand.Abstractions
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System.Threading.Tasks;

    public interface IBrandContainerService
    {
        Task<BrandDTO> GetPortfolioAsync(OperationContext context);

        Task<OperationResponse> GetCustomerAsync(OperationContext context);
    }
}
