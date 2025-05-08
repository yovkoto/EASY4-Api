namespace Light.Easy.Booking.DataAccess
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;

    public class OrderHistoryRepository : EntityFrameworkReadWriteRepository<OrderHistory, DbContext>, IOrderHistoryRepository
    {
        private readonly DbContext dbContext;

        public OrderHistoryRepository(BookingDbContext dbContext) => this.dbContext = dbContext;

        // MS: Mitigate IDENTITY_INSERT exception on PROD from 2025/02/07 onwards
        public async Task<OrderHistory> AttachAndAdd(OrderHistory orderHistory)
        {
            this.dbContext.Attach(orderHistory);

            return await this.Add(orderHistory);
        }

        protected override DbContext GetDbContext() => this.dbContext;
    }
}