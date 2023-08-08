namespace Light.Easy.Web.Log.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;

    public class MonitoringRepository : EntityFrameworkReadWriteRepository<MonitoringEntity, LogDbContext>, IMonitoringRepository
    {
        private readonly LogDbContext dbContext;

        public MonitoringRepository(LogDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override LogDbContext GetDbContext() => this.dbContext;
    }
}
