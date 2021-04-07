namespace Light.Easy.Brand.Abstractions
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System.Threading.Tasks;

    public interface ICustomerService
    {
        Task<ProcessDTO> LoginAsync(OperationContext context);

        Task<CustomerContractCancellationDTO> GetCustomerContractAsync(OperationContext operation);
    }
}
