namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.Data.SqlClient;
    using System.Data;
    using System.Security.Principal;

    public class UserRepository : EntityFrameworkReadWriteRepository<User, DbContext>, IUserRepository
    {
        private readonly DbContext dbContext;

        public UserRepository(AmDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

        // User entity will come with a hashed password so we don't need to hash it again here
        public async Task SaveUserPasswordHistory(User user)
        {
            this.dbContext.Add(new UserPasswordHistory
            {
                //User = user,
                UserId = user.Id,
                Password = user.Password,
            });

            await this.dbContext.SaveChangesAsync();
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
                new SqlParameter("@needle", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(model.Needle) ? (object) DBNull.Value : model.Needle },
                new SqlParameter("@status", SqlDbType.Int) { Value = model.StatusId },
                new SqlParameter("@type", SqlDbType.Int) { Value = model.TypeId },
                new SqlParameter("@sort", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(sort) ? (object) DBNull.Value : sort},
                new SqlParameter("@start", SqlDbType.Int) { Value = model.Paging.Start },
                new SqlParameter("@pageSize", SqlDbType.Int) { Value = model.Paging.PageSize },
                new SqlParameter("@all", SqlDbType.Int) { Direction = ParameterDirection.Output }
            };

            UserFilterResponse res = new UserFilterResponse()
            {
                Paging = model.Paging
            };

            res.TempSet = await this.dbContext.SqlQueryAsync<UserFit>("exec am.sp_userFilter @user, @needle, @status, @type, @sort, @start, @pageSize, @all output", par.ToArray());

            res.Paging.All = int.Parse(par.Where(x=>x.Direction == ParameterDirection.Output).First().Value.ToString());

            return res;
        }

        public async Task<IEnumerable<T>> GetTypes<T>() where T : class => await this.dbContext.Set<T>().ToListAsync();
    }
}
