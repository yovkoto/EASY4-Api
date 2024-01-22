namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.EPM.Abstractions;
    using Light.Easy.Web.EPM.Domain;
    using Microsoft.EntityFrameworkCore;

    public class BlacklistRepository : EntityFrameworkReadWriteRepository<Blacklist, DbContext>, IBlacklistRepository
    {

        private readonly DbContext dbContext;

        public BlacklistRepository(EpmDbContext epmDbContext)
            : base() => this.dbContext = epmDbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
