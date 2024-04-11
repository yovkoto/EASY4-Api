namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;

    public class OrderHistoryRepository : EntityFrameworkReadWriteRepository<OrderHistory, DbContext>, IOrderHistoryRepository
    {
        private readonly DbContext dbContext;

        public OrderHistoryRepository(BookingDbContext dbContext) => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}