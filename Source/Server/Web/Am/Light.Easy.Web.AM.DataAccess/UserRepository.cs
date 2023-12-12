namespace Light.Easy.Web.AM.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.Am.Domain.Filter;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;

    public class UserRepository : EntityFrameworkReadWriteRepository<User, DbContext>, IUserRepository
    {
        private readonly DbContext dbContext;
        private readonly IAccountRepository accountRepository;

        public UserRepository(AmDbContext dbContext, IAccountRepository accountRepository, IHttpContextAccessor httpContext)
            : base(httpContext)
        {
            this.dbContext = dbContext;
            this.accountRepository = accountRepository;
        }

        // User entity will come with a hashed password so we don't need to hash it again here
        public async Task SaveUserPasswordHistory(User user)
        {
            this.dbContext.Add(new UserPasswordHistory
            {
                // User = user,
                UserId = user.Id,
                Password = user.Password,
            });

            await this.dbContext.SaveChangesAsync();
        }

        public async Task<bool> IsPortalAccessRulesFollowed(User user)
        {
            AmDbContext dbContext = this.dbContext as AmDbContext;

            var rule = await dbContext.PortalAccessRules
                .OrderByDescending(r => r.Id)
                // in this version all rules has to have time-from-to
                .Where(x => x.Type != Domain.Enums.AccessTypeEnum.Undefined
                    && x.HourFrom.HasValue
                    && x.HourTo.HasValue
                    && x.DateFrom < x.DateTo)
                .FirstOrDefaultAsync();

            // 2023-09-20 sm => fallback if nothing there then all allowed
            if (rule == null)
            {
                return true;
            }

            var portalRoles = await dbContext.PortalAccessRoles
                .Where(x => x.PortalAccessRuleId == rule.Id)
                .ToListAsync();

            var now = DateTime.Now;

            bool inRole = user.Memberships.Any(membership => portalRoles.Any(pr => pr.RoleId == membership.RoleId));

            bool inTime = rule.HourTo.Value.FromNow() >= now && rule.HourFrom.Value.FromNow() <= now;

            if (inRole)
            {
                if (rule.Type == Domain.Enums.AccessTypeEnum.Block && inTime)
                {
                    return false;
                }
                else if (rule.Type == Domain.Enums.AccessTypeEnum.Block && !inTime)
                {
                    return true;
                }
                else if (rule.Type == Domain.Enums.AccessTypeEnum.Allow && inTime)
                {
                    return true;
                }
                else if (rule.Type == Domain.Enums.AccessTypeEnum.Allow && !inTime)
                {
                    return false;
                }
            }

            // 2023-09-20 sm => better allow than block
            return true;
        }

        public async Task<bool> PasswordIsRepeated(string passwordHash)
        {
            var context = this.dbContext as AmDbContext;
            return await context.UserPasswordHistory.AnyAsync(h => h.Password == passwordHash);
        }

        public async Task<User> AddFirstLogin(string username, string _void, string firstName, string email, string mobile)
        {
            var user = this.dbContext.Add(new User
            {
                Username = username,
                Firstname = firstName,
                Void = _void,
                Email = email,
                Mobile = mobile,
                Status = Easy.Domain.Common.Enums.EUserStatus.@new,
                PositionId = 2,
                SalutationId = 0,
                Memberships = new List<Membership>()
            });

            await this.dbContext.SaveChangesAsync();
            return user.Entity;
        }

        public IQueryable<User> FilterTargetsByNeedle(string needle)
        {
            return this.Query()
                        .Where(u => u.Status == EUserStatus.active &&
                            u.PwChangedDate > DateTime.Now - TimeSpan.FromDays(30) &&
                            u.Username.Contains(needle))
                        .Include(u => u.Position)
                        .Include(u => u.Memberships);
        }

        public async Task<UserFilterResponse> Filter(IPrincipal principal, UserFilterCriteria model)
        {
            var sort = model.GetSort();

            List<SqlParameter> par = new List<SqlParameter>()
            {
                new SqlParameter("@user", SqlDbType.VarChar) { Value = principal.Identity.Name },
                new SqlParameter("@needle", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(model.Needle) ? (object)DBNull.Value : model.Needle },
                new SqlParameter("@status", SqlDbType.Int) { Value = model.StatusId },
                new SqlParameter("@type", SqlDbType.Int) { Value = model.TypeId },
                new SqlParameter("@sort", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(sort) ? (object)DBNull.Value : sort },
                new SqlParameter("@start", SqlDbType.Int) { Value = model.Paging.Start },
                new SqlParameter("@pageSize", SqlDbType.Int) { Value = model.Paging.PageSize },
                new SqlParameter("@all", SqlDbType.Int) { Direction = ParameterDirection.Output }
            };

            UserFilterResponse res = new UserFilterResponse()
            {
                Paging = model.Paging
            };

            res.TempSet = await this.dbContext.SqlQueryAsync<UserFit>("exec am.sp_userFilter @user, @needle, @status, @type, @sort, @start, @pageSize, @all output", par.ToArray());

            res.Paging.All = int.Parse(par.Where(x => x.Direction == ParameterDirection.Output).First().Value.ToString());

            return res;
        }

        public async Task<IEnumerable<T>> GetTypes<T>()
            where T : class
            => await this.dbContext.Set<T>().ToListAsync();

        public async Task<LinqFilterResponse> LinqFilter(IPrincipal principal, UserFilterCriteria model)
        {
            AmDbContext dbContext = this.dbContext as AmDbContext;

            var user = await dbContext.User.FirstOrDefaultAsync(u => u.Username == principal.Identity.Name);

            var typeId = user != null ? user.TypeId : 0;

            IQueryable<LinqUserFilterModelExtended> sql = null;

            if (typeId != (int)EUserType.dealer)
            {
                sql = dbContext.User
                    .Join(
                        dbContext.UserStatusType,
                        user => user.StatusId,
                        status => status.Id,
                        (user, status) => new { User = user })
                    .Join(
                        dbContext.UserPositionType,
                        res => res.User.PositionId,
                        pos => pos.Id,
                        (res, pos) => new { User = res.User })
                    .GroupJoin(
                        dbContext.Account,
                        res => res.User.Void,
                        acc => acc.Id,
                        (res, accs) => new { Id = res.User.Id, Void = res.User.Void, StatusId = res.User.StatusId, TypeId = res.User.TypeId, Username = res.User.Username, accs = accs })
                    .SelectMany(
                        res => res.accs.DefaultIfEmpty(),
                        (res, acc) => new LinqUserFilterModelExtended { Id = res.Id, Void = res.Void, StatusId = res.StatusId, TypeId = res.TypeId, Username = res.Username, StatusCode = acc.StatusCode })
                    .Where(res =>
                        res.Username.Contains(model.Needle ?? string.Empty)
                        && (model.StatusId == default || res.StatusId == model.StatusId)
                        && (model.TypeId == default || res.TypeId == model.TypeId));

                if (typeId == 2)
                {
                    var f = (await this.accountRepository.LinqFilter(principal, new AccountFilterCriteria
                    {
                        Needle = null,
                        StatusId = null,
                        RegionId = null,
                        Paging = new Pagination { Start = 1, PageSize = 100_000 }
                    })).Data as IEnumerable<LinqAccountFilterModel>;

                    // vf
                    var toRemove = sql
                        .GroupJoin(
                            f,
                            res => res.Void,
                            acc => acc.Id,
                            (res, accs) => new { t = res, accs = accs })
                        .SelectMany(
                            res => res.accs.DefaultIfEmpty(),
                            (res, acc) => new { t = res.t, f = acc })
                        .GroupJoin(
                            dbContext.UserAccountFilter
                            .Join(
                                dbContext.User,
                                accF => accF.UserId,
                                u => u.Id,
                                (accF, u) => new { Username = u.Username, UserId = u.Id, FilterTypeId = accF.AccountFilterTypeId })
                            .Where(f =>
                                f.FilterTypeId == 3 && f.UserId == user.Id),
                            res => res.t.Username,
                            accF => accF.Username,
                            (res, accFs) => new { Res = res, AccFs = accFs })
                        .SelectMany(
                            res => res.AccFs.DefaultIfEmpty(),
                            (res, accF) => new { Res = res.Res, AccF = accF })
                        .Where(x => x.Res.f.Id == null && x.AccF.Username == null)
                        .Select(x => x.Res.t);

                    sql = sql.Except(toRemove);
                }
            }

            if (sql == null)
            {
                return new LinqFilterResponse
                {
                    Data = new List<ILinqFilterResponseModel>()
                };
            }

            var all = await sql.CountAsync();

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

            if (model.Sort == null || !model.Sort.Any())
            {
                // No sorting
                await sql
                 .Skip(model.Paging.Start - 1)
                 .Take(model.Paging.PageSize)
                 .ForEachAsync(x => result.Data.Add(new LinqUserFilterModel { Id = x.Id, Username = x.Username, StatusCode = x.StatusCode, TypeId = x.TypeId }));
            }
            else
            {
                var sort = model.Sort.First();

                IOrderedQueryable<LinqUserFilterModelExtended> final = this.GetOrderedQuery(sql, sort, true);

                for (int i = 1; i < model.Sort.Count(); i++)
                {
                    sort = model.Sort.ElementAt(i);
                    final = this.GetOrderedQuery(final, sort);
                }

                await final
                    .Skip(model.Paging.Start - 1)
                    .Take(model.Paging.PageSize)
                    .ForEachAsync(x => result.Data.Add(new LinqUserFilterModel { Id = x.Id, Username = x.Username, StatusCode = x.StatusCode, TypeId = x.TypeId }));
            }

            return result;
        }

        public async Task ApplyGdpr()
        {
            using (var con = this.dbContext.Database.GetDbConnection())
            {
                if (con.State != ConnectionState.Open)
                {
                    await con.OpenAsync();
                }

                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandText = "exec am.sp_applyGdpr";
                    cmd.CommandTimeout = int.MaxValue;

                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        protected override DbContext GetDbContext() => this.dbContext;

        private IOrderedQueryable<LinqUserFilterModelExtended> GetOrderedQuery(IQueryable<LinqUserFilterModelExtended> query, Sort sort, bool mainSort = false)
        {
            switch (sort.Column.ToLower())
            {
                case "id":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.Id)
                            : query.OrderBy(x => x.Id);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<LinqUserFilterModelExtended>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Id)
                            : orderedQuery.ThenBy(x => x.Id);
                    }

                case "void":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.Void)
                            : query.OrderBy(x => x.Void);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<LinqUserFilterModelExtended>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Void)
                            : orderedQuery.ThenBy(x => x.Void);
                    }

                case "statuscode":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.StatusCode)
                            : query.OrderBy(x => x.StatusCode);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<LinqUserFilterModelExtended>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.StatusCode)
                            : orderedQuery.ThenBy(x => x.StatusCode);
                    }

                case "statusid":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.StatusId)
                            : query.OrderBy(x => x.StatusId);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<LinqUserFilterModelExtended>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.StatusId)
                            : orderedQuery.ThenBy(x => x.StatusId);
                    }

                case "typeid":
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.TypeId)
                            : query.OrderBy(x => x.TypeId);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<LinqUserFilterModelExtended>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.TypeId)
                            : orderedQuery.ThenBy(x => x.TypeId);
                    }

                default:
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.Username)
                            : query.OrderBy(x => x.Username);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<LinqUserFilterModelExtended>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Username)
                            : orderedQuery.ThenBy(x => x.Username);
                    }
            }
        }
    }
}
