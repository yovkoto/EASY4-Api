namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using System.Threading.Tasks;

    public interface IUserRepository : IReadWriteRepository<User>
    {
        Task SaveUserPasswordHistory(User user);
        Task<bool> PasswordIsRepeated(string passwordHash);
    }
}
