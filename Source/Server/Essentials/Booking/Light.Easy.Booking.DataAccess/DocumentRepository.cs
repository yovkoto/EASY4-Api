using Light.Easy.Booking.DataAccess.Abstractions;
using Light.Easy.Booking.Domain;
using Light.Easy.Domain.DataAccess;
using Light.Easy.Web.Log.DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Booking.DataAccess
{
    public class DocumentRepository : EntityFrameworkReadWriteRepository<Document, Guid, BookingDbContext>, IDocumentRepository
    {
        private readonly BookingDbContext dbContext;

        public DocumentRepository(BookingDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Document> GetEntities(BookingDbContext context)
        {
            return this.GetDbContext().Set<Document>();
        }

        protected override Guid GetKey(Document entity)
        {
            return entity.id;
        }

        protected override BookingDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
