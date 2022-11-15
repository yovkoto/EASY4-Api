namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.AM.Domain.Models;
    using System.Threading.Tasks;

    public interface IUserService
    {
        Task<UserDTO> Login(UserRequest model);
    }
}
