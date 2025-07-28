namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class UserTanRepository : EntityFrameworkReadWriteRepository<UserTan, DbContext>, IUserTanRepository
    {
        private readonly DbContext dbContext;

        public UserTanRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

        public async Task<UserTan> ValidateTan(TanDTO tan)
        {
            var c = (AmDbContext)this.dbContext;

            var t = await c.UserTan
                .Join(c.User, t => t.UserId, u => u.Id, (t, u) => new { T = t, U = u })
                .Where(x => x.U.Username == tan.Username) // && x.T.Used == null) // && x.T.TypeId == tan.TypeId)
                .Select(x => x.T)
                // .Include(x => x.User)
                .OrderByDescending(x => x.Created)
                .FirstOrDefaultAsync();

            if (t.ValidUntil < DateTime.Now)
            {
                throw new EasyException(ErrorCodes.Container.Am.TanLifetime);
            }

            if (t.Tan != tan.Code)
            {
                return t;
            }

            t.Used = true;

            await this.Update(t);

            return t;
        }

        public async Task<UserTan> ValidateTanTyped(TanDTO tan)
        {
            var c = (AmDbContext)this.dbContext;

            var t = await c.UserTan
                .Join(c.User, t => t.UserId, u => u.Id, (t, u) => new { T = t, U = u })
                .Where(x => x.U.Username == tan.Username && x.T.TypeId == tan.TypeId)
                .Select(x => x.T)
                .OrderByDescending(x => x.Created)
                .FirstOrDefaultAsync();

            if (t.ValidUntil < DateTime.Now)
            {
                throw new EasyException(ErrorCodes.Container.Am.TanExistingCustomerLifetime);
            }

            if (t.Tan != tan.Code)
            {
                throw new EasyException(ErrorCodes.Container.Am.TanExistingCustomerWrong);
            }

            t.Used = true;

            await this.Update(t);

            return t;
        }
    }
}
