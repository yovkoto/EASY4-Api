namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;

    public class PaymentRepository : EntityFrameworkReadWriteRepository<Payment, DbContext>, IPaymentRepository
    {
        private readonly DbContext dbContext;

        public PaymentRepository(BookingDbContext dbContext) => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
