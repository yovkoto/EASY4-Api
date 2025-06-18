namespace Light.Easy.Scim.BusinessLogic.Abstractions
{
    using Light.Easy.Scim.Domain.DTO;
    using System.Threading.Tasks;

    public interface IAccountService
    {
        Task CreateAccountAsync(AccountTableDto dto);
    }

}
