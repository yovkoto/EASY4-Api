namespace Light.Easy.Dsl.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;

    public interface IDslService
    {
        Task<string> LoginCustomer(OperationContextTyped<CustomerLogin> message);
    }
}
