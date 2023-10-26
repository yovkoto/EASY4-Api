namespace Light.Easy.Web.Am.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Reflection;
    using System.Security.Principal;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.Am.Domain.Filter;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;

    public class AccountRepository : EntityFrameworkReadWriteRepository<Account, DbContext>, IAccountRepository
    {
        private readonly DbContext dbContext;

        public AccountRepository(AmDbContext dbContext, IHttpContextAccessor httpContext)
            : base(httpContext)
        {
            this.dbContext = dbContext;
        }

        protected override DbContext GetDbContext() => this.dbContext;

        public async Task<AccountPropertiesResponse> GetAllPropertiesWithoutFraudCounter(AccountFilterCriteria model, IList<AccountFitLevel> voidLevels, IPrincipal principal)
        {
            if (model.Paging.Start == 0)
                model.Paging.Start = 1;

            AmDbContext dbContext = (AmDbContext)this.dbContext;

            IQueryable<AccountProperties> res = dbContext.AccountProperties.Where(x => x.FraudCounter == 0);
            IQueryable<Account> accounts = dbContext.Account.AsQueryable();

            IEnumerable<AccountPropertiesDTO> accountsPropsDTO = MappingProfile.MapperInstance.Map<IEnumerable<AccountPropertiesDTO>>(res);

            var joinedData = accountsPropsDTO
                .Join(accounts, resItem => resItem.Id, accountItem => accountItem.Id, (resItem, accountItem) => new
                {
                    accountItem.Id,
                    accountItem.Name,
                    accountItem.Level,
                    accountItem.Street,
                    accountItem.VbName,
                    accountItem.VlName,
                    accountItem.RegistrationDate,
                    resItem.TanAuthDateSet,
                });

            var finalJoinedData = joinedData
                .Join(voidLevels, joinedItem => joinedItem.Id, voidLevel => voidLevel.Id, (joinedItem, voidLevel) => new
                {
                    joinedItem.Id,
                    joinedItem.Name,
                    joinedItem.Level,
                    joinedItem.Street,
                    joinedItem.VbName,
                    joinedItem.VlName,
                    joinedItem.RegistrationDate,
                    joinedItem.TanAuthDateSet,
                    voidLevel.VoidL1,
                    voidLevel.VoidL2,
                });

            if (model.Sort != null)
            {
                string sortColumn = model.Sort.ElementAt(0).Column;
                sortColumn = char.ToUpper(sortColumn[0]) + sortColumn[1..];
                bool isAscending = model.Sort.ElementAt(0).Direction == ESortDirection.asc;

                if (isAscending)
                    finalJoinedData = finalJoinedData.OrderBy(x => x.GetType().GetProperty(sortColumn).GetValue(x, null));
                else
                    finalJoinedData = finalJoinedData.OrderByDescending(x => x.GetType().GetProperty(sortColumn).GetValue(x, null));
            }

            if (model.Needle != string.Empty)
            {
                Account account = await this.GetByVoid(model.Needle)
                    ?? throw new EasyException("Invalid void");

                var foundUser = finalJoinedData.First(x => x.Id == account.Id)
                    ?? throw new EasyException("Account is not in the whitelist");

                return new AccountPropertiesResponse
                {
                    Data = new List<object> { foundUser },
                    Paging = new Pagination
                    {
                        All = 1,
                        PageSize = model.Paging.PageSize,
                        Start = model.Paging.Start
                    }
                };
            }

            int totalCount = await res.CountAsync();

            var pageOfData = finalJoinedData
                .Skip(model.Paging.Start - 1)
                .Take(model.Paging.PageSize)
                .ToList();

            return new AccountPropertiesResponse
            {
                Data = pageOfData,
                Paging = new Pagination
                {
                    All = totalCount,
                    PageSize = model.Paging.PageSize,
                    Start = model.Paging.Start
                }
            };
        }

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
                new SqlParameter("@status", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(model.StatusId) ? (object)DBNull.Value : model.StatusId},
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
                new SqlParameter("@sort", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(sort) ? (object)DBNull.Value : sort},
                new SqlParameter("@query", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(query) ? (object)DBNull.Value : query},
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

        public async Task<LinqFilterResponse> LinqFilter(IPrincipal principal, AccountFilterCriteria model)
        {
            AmDbContext dbContext = this.dbContext as AmDbContext;

            IQueryable<LinqAccountFilterModel> tResult;

            var tByAdmin = dbContext.Account
                .Join(
                    dbContext.UserAccountFilter,
                    acc => 4,
                    f => f.AccountFilterTypeId,
                    (acc, f) => new { Account = acc, F = f })
                .Join(
                    dbContext.User,
                    res => res.F.UserId,
                    u => u.Id,
                    (res, u) => new { Account = res.Account, F = res.F, User = u })
                .Where(res => res.F.AccountFilterTypeId == 4 && res.User.Username == principal.Identity.Name)
                .Select(res => new LinqAccountFilterModel { Id = res.Account.Id, VoidL1 = null, VoidL2 = null });

            var tByControllerId = dbContext.Account
                .Join(
                    dbContext.UserAccountFilter,
                    acc => acc.ControllerId,
                    f => f.FilterValue,
                    (acc, f) => new { Account = acc, Filter = f })
                .Join(
                    dbContext.User,
                    res => res.Filter.UserId,
                    u => u.Id,
                    (res, u) => new { Account = res.Account, Filter = res.Filter, User = u })
                .GroupJoin(
                    tByAdmin,
                    res => res.Account.Id,
                    t => t.Id,
                    (res, t) => new { Res = res, TObjs = t })
                .SelectMany(
                    res => res.TObjs.DefaultIfEmpty(),
                    (res, t) => new { Account = res.Res.Account, Filter = res.Res.Filter, User = res.Res.User, T = t })
                .Where(res => string.IsNullOrWhiteSpace(res.T.Id)
                    && res.Filter.AccountFilterTypeId == 1
                    && res.User.Username == principal.Identity.Name)
                .Select(res => new LinqAccountFilterModel { Id = res.Account.Id, VoidL1 = null, VoidL2 = null });

            tResult = tByAdmin.Concat(tByControllerId);

            var tByRegion = dbContext.Account
                .Join(
                    dbContext.UserAccountFilter,
                    acc => acc.RegionId,
                    f => f.FilterValue,
                    (acc, f) => new { Account = acc, Filter = f })
                .Join(
                    dbContext.User,
                    res => res.Filter.UserId,
                    u => u.Id,
                    (res, u) => new { Account = res.Account, Filter = res.Filter, User = u })
                .GroupJoin(
                    tResult,
                    res => res.Account.Id,
                    t => t.Id,
                    (res, t) => new { Res = res, TObjs = t })
                .SelectMany(
                    res => res.TObjs.DefaultIfEmpty(),
                    (res, t) => new { Account = res.Res.Account, Filter = res.Res.Filter, User = res.Res.User, T = t })
                .Where(res => string.IsNullOrWhiteSpace(res.T.Id)
                    && res.Filter.AccountFilterTypeId == 3
                    && res.User.Username == principal.Identity.Name)
                .Select(res => new LinqAccountFilterModel { Id = res.Account.Id, VoidL1 = null, VoidL2 = null });

            tResult = tResult.Concat(tByRegion);

            var tBySubtitution = dbContext.Account
                .Join(
                    dbContext.UserAccountFilter,
                    acc => acc.ControllerId,
                    f => f.FilterValue,
                    (acc, f) => new { Account = acc, Filter = f })
                .Join(
                    dbContext.User,
                    res => res.Filter.UserId,
                    u => u.Id,
                    (res, u) => new { Account = res.Account, Filter = res.Filter, User = u })
                .Join(
                    dbContext.UserSubstitution,
                    res => res.User.Id,
                    us => us.TargetId,
                    (res, us) => new { Account = res.Account, Filter = res.Filter, Substitution = us })
                .Where(res => res.Filter.AccountFilterTypeId == 1
                    && DateTime.Now >= res.Substitution.From
                    && DateTime.Now <= res.Substitution.To)
                .Select(res => new LinqAccountFilterModel { Id = res.Account.Id, VoidL1 = null, VoidL2 = null });

            tResult = tResult.Concat(tBySubtitution);

            tResult = dbContext.Account
                .Join(
                    tResult,
                    acc => acc.Id,
                    t => t.Id,
                    (acc, t) => new { Account = acc, T = t })
                .Join(
                    dbContext.AccountStatusType,
                    res => res.Account.StatusCode,
                    ast => ast.Id,
                    (res, ast) => res)
                .Join(
                    dbContext.AccountRegionType,
                    res => res.Account.RegionId,
                    art => art.Id,
                    (res, art) => res)
                .GroupJoin(
                    dbContext.Account,
                    res => res.Account.ParentId,
                    a2 => a2.Id,
                    (res, a2s) => new { Account = res.Account, A2s = a2s })
                .SelectMany(
                    res => res.A2s.DefaultIfEmpty(),
                    (res, a2) => new { Account = res.Account, A2 = a2 })
                .GroupJoin(
                    dbContext.Account,
                    res => res.A2.ParentId,
                    a1 => a1.Id,
                    (res, a1s) => new { Account = res.Account, A1s = a1s, A2 = res.A2 })
                .SelectMany(
                    res => res.A1s.DefaultIfEmpty(),
                    (res, a1) => new { Account = res.Account, A1 = a1, A2 = res.A2 })
                .Where(res => res.Account.Id.Contains(model.Needle ?? string.Empty)
                    && (string.IsNullOrWhiteSpace(model.StatusId) || model.StatusId == "0" || model.StatusId == res.Account.StatusCode)
                    && (string.IsNullOrWhiteSpace(model.RegionId) || model.RegionId == res.Account.RegionId))
                .Select(res => new LinqAccountFilterModel { Id = res.Account.Id, VoidL1 = null, VoidL2 = null });

            var vhView = await dbContext.SqlQueryAsync<LinqAccountFilterModel>("select id, voidl1, voidl2 from am.VAccountHierarchy");

            var all = await tResult.CountAsync();

            model.Paging.All = all;

            var result = new LinqFilterResponse
            {
                Data = new List<ILinqFilterResponseModel>(),
                Paging = new Pagination
                {
                    All = model.Paging.All,
                    PageSize = model.Paging.PageSize,
                    Start = model.Paging.Start
                }
            };

            if (model.Paging.Start == 0)
            {
                model.Paging.Start = 1;
            }

            var final = await tResult
                .OrderBy(x => x.Id)
                .Skip(model.Paging.Start - 1)
                .Take(model.Paging.PageSize)
                .ToListAsync();

            final
                .Join(
                    vhView,
                    res => res.Id,
                    h => h.Id,
                    (res, h) => new LinqAccountFilterModel { Id = res.Id, VoidL1 = h.VoidL1, VoidL2 = h.VoidL2 })
                .ToList()
                .ForEach(x => result.Data.Add(x));

            return result;
        }
    }
}