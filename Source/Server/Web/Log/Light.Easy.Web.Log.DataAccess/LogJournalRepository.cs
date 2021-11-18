namespace Light.Easy.Web.Log.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;

    public class LogJournalRepository : EntityFrameworkReadWriteRepository<LogJournal, LogDbContext>, ILogJournalService
    {
        private readonly LogDbContext dbContext;

        public LogJournalRepository(LogDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override LogDbContext GetDbContext() => this.dbContext;
    }
}
