namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.EntityFrameworkCore;

    public class MessageStatusRepository : EntityFrameworkReadWriteRepository<MessageStatus, DbContext>, IMessageStatusRepository
    {
        private readonly DbContext dbContext;

        public MessageStatusRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
