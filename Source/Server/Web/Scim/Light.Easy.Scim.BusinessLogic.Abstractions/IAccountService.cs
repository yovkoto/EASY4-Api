namespace Light.Easy.Scim.BusinessLogic.Abstractions
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses;
    using Light.Easy.Scim.Domain.DataAccess.Entities;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IAccountService
    {
        Task<List<GetAccountDto>> GetAllAccountsAsync();

        Task<ScimAccount> GetAccountByIdAsync(string uId);

        Task<string> CreateAccountAsync(CreateAccountRequest dto);

        Task<ScimServiceResponse> UpdateAccountAsync(string uId, UpdateAccountRequest dto);

        Task<ScimServiceResponse> GrantAccessRight(string uId, string accessRightName);

        Task<ScimServiceResponse> RevokeAccessRight(string uId, string accessRightName);

        Task<ScimServiceResponse> DeleteAccountAsync(string uId);

        Task<ScimServiceResponse> TestAsync();

        Task<object> TESTRETRIEVE();
    }
}
