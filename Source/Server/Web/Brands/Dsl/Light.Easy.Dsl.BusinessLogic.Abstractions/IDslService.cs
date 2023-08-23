namespace Light.Easy.Dsl.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Dsl.Domain.Dtos.Requests;
    using Light.Easy.Dsl.Domain.Dtos.Responses;

    public interface IDslService
    {
        Task<LoginCustomerResponseDto> LoginCustomer(LoginCustomerRequestDto message);
    }
}
