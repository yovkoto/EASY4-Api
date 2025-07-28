namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System.Threading.Tasks;

    public class DocumentRepository : EntityFrameworkReadWriteRepository<Document, DbContext>, IDocumentRepository
    {
        private readonly DbContext dbContext;

        public DocumentRepository(BookingDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

        public async Task<Document> GetByName(string name) => await this.Query().FirstOrDefaultAsync(x => x.Name == name);
    }
}
