namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.EntityFrameworkCore;

    public class GroupMembershipRepository : EntityFrameworkReadWriteRepository<GroupMembership, DbContext>, IGroupMembershipRepository
    {
        private readonly DbContext dbContext;

        public GroupMembershipRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
