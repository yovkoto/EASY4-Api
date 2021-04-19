namespace Light.Easy.Web.Otelo.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain.Model;
    using System.Threading.Tasks;

    public interface ICustomerService
    {
        Task<ProcessDTO> LoginAsync(OperationContext context);

        Task<CustomerContractCancellationDTO> GetCustomerContractsAsync(OperationContext operation);

        Task<bool> SetTerminationCancellation(OperationContext operation, AuthToken token);

        Task<bool> SetDismissalCancellation(OperationContext operation, AuthToken token);
    }
}