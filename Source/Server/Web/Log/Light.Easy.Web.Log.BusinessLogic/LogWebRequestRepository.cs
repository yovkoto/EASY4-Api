namespace Light.Easy.Web.Log.BusinessLogic
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.DataAccess;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class LogWebRequestRepository : EntityFrameworkReadWriteRepository<LogWebRequest, int, LogDbContext>, ILogWebRequestService
    {
        private readonly LogDbContext dbContext;

        public LogWebRequestRepository(LogDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<LogWebRequest> GetEntities(LogDbContext context)
        {
            return this.GetDbContext().Set<LogWebRequest>();
        }

        protected override int GetKey(LogWebRequest entity)
        {
            return entity.Id;
        }

        protected override LogDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
