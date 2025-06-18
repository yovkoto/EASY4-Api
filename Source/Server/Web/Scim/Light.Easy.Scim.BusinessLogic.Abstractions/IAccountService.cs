namespace Light.Easy.Scim.BusinessLogic.Abstractions
{
    using Light.Easy.Scim.Domain.Classes.DTO.DB;
    using System.Threading.Tasks;

    public interface IAccountService
    {
        Task<ServiceResponse> CreateAccountAsync(Account dto);

        Task<ServiceResponse> UpdateAccountAsync(string uId, Account dto);

    }

}
