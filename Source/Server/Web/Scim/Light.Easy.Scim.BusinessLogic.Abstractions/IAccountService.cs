namespace Light.Easy.Scim.BusinessLogic.Abstractions
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using System.Threading.Tasks;

    public interface IAccountService
    {
        Task<ServiceResponse> CreateAccountAsync(ScimAccountDto dto);

        Task<ServiceResponse> UpdateAccountAsync(string uId, ScimAccountDto dto);

    }

}
