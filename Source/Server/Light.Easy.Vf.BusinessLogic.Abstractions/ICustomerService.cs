namespace Light.Easy.Vf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System.Threading.Tasks;

    public interface ICustomerService
    {
        Task<ProcessDTO> LoginAsync(OperationContext context);
    }
}
