namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class BookingRepository : EntityFrameworkReadWriteRepository<Process, Guid, DbContext>, IBookingRepository
    {
        private readonly DbContext dbContext;

        public BookingRepository(BookingDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Process> GetEntities(DbContext context)
        {
            return this.GetDbContext().Set<Process>();
        }

        protected override Guid GetKey(Process entity)
        {
            return entity.Id;
        }

        protected override DbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
