namespace Light.Easy.Web.Log.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;

    public class LogEventRepository : EntityFrameworkReadWriteRepository<LogEvent, LogDbContext>, ILogEventService
    {
        private readonly LogDbContext dbContext;

        public LogEventRepository(LogDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override LogDbContext GetDbContext() => this.dbContext;
    }
}
