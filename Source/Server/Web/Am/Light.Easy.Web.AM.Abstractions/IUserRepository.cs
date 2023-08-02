namespace Light.Easy.Web.AM.Abstractions
{
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Threading.Tasks;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain.Filter;
    using Light.Easy.Web.AM.Domain.Models;

    public interface IUserRepository : IReadWriteRepository<User>
    {
        Task SaveUserPasswordHistory(User user);

        Task<bool> PasswordIsRepeated(string passwordHash);

        Task<User> AddFirstLogin(string username, string _void, string firstName, string email, string mobile);

        Task<UserFilterResponse> Filter(IPrincipal pricipal, UserFilterCriteria model);

        Task<LinqFilterResponse> LinqFilter(IPrincipal principal, UserFilterCriteria model);

        Task<IEnumerable<T>> GetTypes<T>() where T : class;

        Task<bool> IsPortalAccessRulesFollowed(User user);

        Task ApplyGdpr();
    }
}
