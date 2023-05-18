namespace Light.Easy.Web.Am.DataAccess
{
    using Light.Easy.Domain.Data;
    using System.Linq;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using System.Threading.Tasks;
    using Light.Easy.Web.Am.Domain.Filter;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using Light.Easy.Domain.Common;
    using System;
    using Light.Easy.Domain.Data.DTO;
    using System.Security.Principal;

    public class AccountRepository : EntityFrameworkReadWriteRepository<Account, DbContext>, IAccountRepository
    {
        private readonly DbContext dbContext;

        public AccountRepository(AmDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

        public async Task<AccountProperties> GetProperties(string key) => await ((AmDbContext)this.dbContext).AccountProperties
                .Where(x => x.Id == key)
                .FirstOrDefaultAsync();

        public async Task AddProperties(AccountProperties properties) => await ((AmDbContext)this.dbContext).AccountProperties
                .AddAsync(properties);

        public async Task<IEnumerable<AccountFitStructure>> GetStructure(string id)
        {
            List<SqlParameter> par = new List<SqlParameter>()
            {
                new SqlParameter("@id", SqlDbType.VarChar) { Value = id }
            };

            return await this.dbContext.SqlQueryAsync<AccountFitStructure>("exec am.sp_getAccountStructure @id", par.ToArray());
        }

        public async Task<AccountFilterResponse> Filter(IPrincipal principal, AccountFilterCriteria model)
        {
            List<SqlParameter> par = new List<SqlParameter>()
            {
                new SqlParameter("@user", SqlDbType.VarChar) { Value = principal.Identity.Name },
                new SqlParameter("@needle", SqlDbType.VarChar) { Value = model.Needle },
                new SqlParameter("@status", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(model.StatusId)? (object)DBNull.Value : model.StatusId},
                new SqlParameter("@region", SqlDbType.VarChar) { Value = model.Regions != null ? string.Join(Defaults.DefaultListSeparator, model.Regions) : (object)DBNull.Value },
                new SqlParameter("@start", SqlDbType.Int) { Value = model.Paging.Start },
                new SqlParameter("@pageSize", SqlDbType.Int) { Value = model.Paging.PageSize },
                new SqlParameter("@all", SqlDbType.Int) { Direction = ParameterDirection.Output }
            };

            AccountFilterResponse res = new AccountFilterResponse()
            {
                Paging = model.Paging
            };

            res.TempSet = await this.dbContext.SqlQueryAsync<AccountFitLevel>("exec am.sp_accountFilter @user, @needle, @status, @region, @start, @pageSize, @all output", par.ToArray());

            res.Paging.All = int.Parse(par.Where(x => x.Direction == ParameterDirection.Output).First().Value.ToString());

            return res;
        }

        public async Task<AccountQueryResponse> Query(IPrincipal principal, AccountQueryCriteria model)
        {
            var sort = model.GetSort();
            var query = model.GetQuery();

            List<SqlParameter> par = new List<SqlParameter>()
            {
                new SqlParameter("@user", SqlDbType.VarChar) { Value = principal.Identity.Name },
                new SqlParameter("@sort", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(sort) ? (object) DBNull.Value : sort},
                new SqlParameter("@query", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(query) ? (object) DBNull.Value : query},
                new SqlParameter("@start", SqlDbType.Int) { Value = model.Paging.Start },
                new SqlParameter("@pageSize", SqlDbType.Int) { Value = model.Paging.PageSize },
                new SqlParameter("@all", SqlDbType.Int) { Direction = ParameterDirection.Output }
            };

            AccountQueryResponse res = new AccountQueryResponse()
            {
                Paging = model.Paging
            };

            res.TempSet = await this.dbContext.SqlQueryAsync<AccountFitLevel>("exec am.sp_accountQuery @user, @sort, @query, @start, @pageSize, @all output", par.ToArray());

            res.Paging.All = int.Parse(par.Where(x => x.Direction == ParameterDirection.Output).First().Value.ToString());

            return res;
        }


        public async Task<Account> GetByVoid(string @void) => await ((AmDbContext)this.dbContext).Account
                .Where(x => x.Id == @void)
                .FirstOrDefaultAsync();
    }
}