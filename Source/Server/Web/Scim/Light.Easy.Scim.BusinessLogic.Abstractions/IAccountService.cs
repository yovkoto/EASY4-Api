namespace Light.Easy.Scim.BusinessLogic.Abstractions
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IAccountService
    {
        Task<ServiceResponse> CreateAccountAsync(ScimAccountDto dto);

        Task<ServiceResponse> UpdateAccountAsync(string uId, ScimAccountDto dto);

        Task<List<GroupDto>> GetAllAccountsAsync();

        Task<GroupDto> GetAccountByIdAsync(string uId);

    }

}
