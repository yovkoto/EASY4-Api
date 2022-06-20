namespace Light.Easy.Web.Log.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;

    public class LogWebRequestRepository : EntityFrameworkReadWriteRepository<LogWebRequest, LogDbContext>, ILogWebRequestService
    {
        private readonly LogDbContext dbContext;

        public LogWebRequestRepository(LogDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override LogDbContext GetDbContext() => this.dbContext;
    }
}
