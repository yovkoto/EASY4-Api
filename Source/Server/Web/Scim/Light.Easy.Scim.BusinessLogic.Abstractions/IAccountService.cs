namespace Light.Easy.Scim.BusinessLogic.Abstractions
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IAccountService
    {
        Task<ScimServiceResponse> CreateAccountAsync(ScimAccountDto dto);

        Task<ScimServiceResponse> UpdateAccountAsync(string uId, ScimAccountDto dto);

        Task<List<GetAccountResponse>> GetAllAccountsAsync();

        Task<GetAccountResponse> GetAccountByIdAsync(string uId);
    }
}
