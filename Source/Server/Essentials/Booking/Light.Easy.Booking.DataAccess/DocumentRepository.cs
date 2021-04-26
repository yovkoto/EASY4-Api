namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class DocumentRepository : EntityFrameworkReadWriteRepository<Document, Guid, DbContext>, IDocumentRepository
    {
        //private readonly BookingDbContext dbContext;
        private readonly DbContext dbContext;

        public DocumentRepository(DbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Document> GetEntities(DbContext context)
        {
            return this.GetDbContext().Set<Document>();
        }

        protected override Guid GetKey(Document entity)
        {
            return entity.Id;
        }

        protected override DbContext GetDbContext()
        {
            return this.dbContext;
        }

        public async Task<Document> GetByName(string name) => 
            await this.Query()
                .Where(x => x.Name == name)
                .FirstOrDefaultAsync();
    }
}
