namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;

    public class OrderConfigRepository : EntityFrameworkReadWriteRepository<OrderConfig, DbContext>, IOrderConfigRepository
    {
        private readonly DbContext dbContext;

        public OrderConfigRepository(BookingDbContext dbContext) => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

    }
}