namespace Light.Easy.Dsl.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Dsl.Domain.Dtos.Requests;

    public interface IDslService
    {
        Task<bool> LoginCustomer(LoginCustomerRequestDto message);
    }
}
