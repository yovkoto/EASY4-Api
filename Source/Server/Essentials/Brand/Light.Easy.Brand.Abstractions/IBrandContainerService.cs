namespace Light.Easy.Brand.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;

    public interface IBrandContainerService
    {
        Task<BrandDTO> GetPortfolioAsync(OperationContext context);

        Task<ProcessDTO> GetCustomerAsync(OperationContext context);

        Task<OrderDTO> InitiateAsync(OperationContext context);

        Task<ContractDTO> ConfirmAsync(OperationContext context);
    }
}
