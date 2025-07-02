namespace Light.Easy.Web.Log.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;

    public class SentNotificationEmailRepository : EntityFrameworkReadWriteRepository<SentEmailNotificationEntity, LogDbContext>, ISentNotificationEmailRepository
    {
        private readonly LogDbContext dbContext;

        public SentNotificationEmailRepository(LogDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override LogDbContext GetDbContext() => this.dbContext;
    }
}
