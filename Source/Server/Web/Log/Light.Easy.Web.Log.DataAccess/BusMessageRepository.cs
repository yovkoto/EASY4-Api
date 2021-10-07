namespace Light.Easy.Web.Log.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;

    public class BusMessageRepository : EntityFrameworkReadWriteRepository<BusMessageEntity, string, LogDbContext>, IBusMessageRepository
    {
        private readonly LogDbContext dbContext;

        public BusMessageRepository(LogDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override LogDbContext GetDbContext() => this.dbContext;
        protected override DbSet<BusMessageEntity> GetEntities(LogDbContext context) => context.Set<BusMessageEntity>();
        protected override string GetKey(BusMessageEntity entity) => entity.Id;
    }
}
