using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.DataAccess.Abstractions;
using Light.Easy.Web.Am.Domain;
using Light.Easy.Web.Am.Domain.Filter;
using Light.Easy.Web.Am.Domain.Models;
using Light.Easy.Web.AM.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Web.Am.Abstractions
{
    public interface IAccountRepository : IReadWriteRepository<Account>
    {
        Task<Account> GetByVoid(string @void);

        Task<AccountProperties> GetProperties(string key);

        Task<AccountFilterResponse> Filter(IPrincipal principal, AccountFilterCriteria model);

        Task<AccountQueryResponse> Query(IPrincipal principal, AccountQueryCriteria model);

        Task<IEnumerable<AccountFitStructure>> GetStructure(string id);

        Task<IEnumerable<LinqAccountFilterModel>> LinqFilter(IPrincipal principal, AccountFilterCriteria model);
    }
}
