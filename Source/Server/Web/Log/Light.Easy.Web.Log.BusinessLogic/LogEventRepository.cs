namespace Light.Easy.Web.Log.BusinessLogic
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.DataAccess;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class LogEventRepository : EntityFrameworkReadWriteRepository<LogEvent, int, LogDbContext>, ILogEventService
    {
        private readonly LogDbContext dbContext;

        public LogEventRepository(LogDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<LogEvent> GetEntities(LogDbContext context)
        {
            return this.GetDbContext().Set<LogEvent>();
        }

        protected override int GetKey(LogEvent entity)
        {
            return entity.Id;
        }

        protected override LogDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
