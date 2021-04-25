namespace Light.Easy.Web.Log.BusinessLogic
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.DataAccess;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class LogJournalRepository : EntityFrameworkReadWriteRepository<LogJournal, int, LogDbContext>, ILogJournalService
    {
        private readonly LogDbContext dbContext;

        public LogJournalRepository(LogDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<LogJournal> GetEntities(LogDbContext context)
        {
            return this.GetDbContext().Set<LogJournal>();
        }

        protected override int GetKey(LogJournal entity)
        {
            return entity.Id;
        }

        protected override LogDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
