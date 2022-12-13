namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.EntityFrameworkCore;

    public class MembershipRepository : EntityFrameworkReadWriteRepository<Membership, DbContext>, IMembershipRepository
    {
        private readonly DbContext dbContext;

        public MembershipRepository(AmDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
