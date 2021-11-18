namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System.Threading.Tasks;

    public class BookingRepository : EntityFrameworkReadWriteRepository<Process, DbContext>, IBookingRepository
    {
        private readonly DbContext dbContext;

        public BookingRepository(BookingDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
