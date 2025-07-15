namespace Light.Easy.Scim.BusinessLogic.Abstractions
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IAccountService
    {
        Task<List<ScimAccountWithGroupsDto>> GetAllAccountsAsync();

        Task<ScimAccountWithGroupsDto> GetAccountByIdAsync(string uId);

        Task<ScimServiceResponse> CreateAccountAsync(ScimAccountWithPasswordDto dto);

        Task<ScimServiceResponse> UpdateAccountAsync(string uId, ScimAccountDto dto);

        Task<ScimServiceResponse> GrantAccessRight(string uId, string accessRightName);

        Task<ScimServiceResponse> RevokeAccessRight(string uId, string accessRightName);

        Task<ScimServiceResponse> DeleteAccountAsync(string uId);
    }
}
