namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using System.Linq;
    using System.Threading.Tasks;

    public interface IUserRepository : IReadWriteRepository<User>
    {
        Task SaveUserPasswordHistory(User user);
        Task<bool> PasswordIsRepeated(string passwordHash);
        Task<User> AddFirstLogin(string username, string _void, string firstName, string email, string mobile);
    }
}
