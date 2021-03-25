namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class BookingRepository : EntityFrameworkReadWriteRepository<Process, Guid, BookingDbContext>, IBookingRepository
    {
        private readonly BookingDbContext dbContext;

        public BookingRepository(BookingDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Process> GetEntities(BookingDbContext context)
        {
            return this.GetDbContext().Set<Process>();
        }

        protected override Guid GetKey(Process entity)
        {
            return entity.id;
        }

        protected override BookingDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
