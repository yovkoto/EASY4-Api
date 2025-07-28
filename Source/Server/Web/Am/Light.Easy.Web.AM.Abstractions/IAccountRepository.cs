namespace Light.Easy.Web.Am.Abstractions
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.Am.Domain.Filter;
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Threading.Tasks;

    public interface IAccountRepository : IReadWriteRepository<Account>
    {
        Task<AccountPropertiesResponse> GetAllPropertiesWithoutFraudCounter(AccountFilterCriteria model, IList<AccountFitLevel> voidLevels, IPrincipal principal);

        Task<Account> GetByVoid(string @void);

        Task<AccountProperties> GetProperties(string key);

        Task<AccountFilterResponse> Filter(IPrincipal principal, AccountFilterCriteria model);

        Task<AccountQueryResponse> Query(IPrincipal principal, AccountQueryCriteria model);

        Task<IEnumerable<AccountFitStructure>> GetStructure(string id);

        Task<LinqFilterResponse> LinqFilter(IPrincipal principal, AccountFilterCriteria model);
    }
}
