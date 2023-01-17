namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain.Filter;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IUserRepository : IReadWriteRepository<User>
    {
        Task SaveUserPasswordHistory(User user);
        Task<bool> PasswordIsRepeated(string passwordHash);
        Task<User> AddFirstLogin(string username, string _void, string firstName, string email, string mobile);
        Task<UserFilterResponse> Filter(UserFilterCriteria model);
        Task<IEnumerable<T>> GetTypes<T>() where T : class;
    }
}
