namespace Light.Easy.Web.Log.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;

    public class SendMessageLogRepository : EntityFrameworkReadWriteRepository<SendMessageLogEntity, LogDbContext>, ISendMessageLogRepository
    {
        private readonly LogDbContext dbContext;

        public SendMessageLogRepository(LogDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override LogDbContext GetDbContext() => this.dbContext;
    }
}