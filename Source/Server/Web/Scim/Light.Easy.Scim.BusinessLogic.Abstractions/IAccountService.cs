namespace Light.Easy.Scim.BusinessLogic.Abstractions
{
    using Light.Easy.Scim.Domain.DTO;
    using System.Threading.Tasks;

    public interface IAccountService
    {
        Task<ServiceResponse> CreateAccountAsync(AccountTableDto dto);

        Task<ServiceResponse> UpdateAccountAsync(string uId, AccountTableDto dto);

    }

}
