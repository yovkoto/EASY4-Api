namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class MembershipRepository : EntityFrameworkReadWriteRepository<Membership, DbContext>, IMembershipRepository
    {
        private readonly DbContext dbContext;

        public MembershipRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

        public async Task AddRolesToUser(Guid userId, IEnumerable<string> roles)
        {
            var roleList = roles.ToList();

            // If TemoShopManager is present, also add TemoDealer
            if (roleList.Contains(Roles.TemoShopManager) && !roleList.Contains(Roles.Temo.Dealer))
            {
                roleList.Add(Roles.Temo.Dealer);
                roleList.Remove(Roles.TemoShopManager);
            }

            var ctx = this.dbContext as AmDbContext;
            var all = ctx.Role.ToList()
                .Join(roleList, r => r.Name, x => x, (r, x) => new { id = r.Id })
                .Select(x => new Membership()
                {
                    RoleId = x.id,
                    UserId = userId
                })
                .ToList();

            await this.AddRange(all);
        }

        public async Task Clear(Guid userId) => await this.RemoveRange(this.Query().Where(x => x.UserId == userId).ToList());
    }
}
