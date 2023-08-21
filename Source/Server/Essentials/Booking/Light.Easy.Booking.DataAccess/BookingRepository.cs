namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;

    public class BookingRepository : EntityFrameworkReadWriteRepository<Process, DbContext>, IBookingRepository
    {
        private readonly DbContext dbContext;

        public BookingRepository(BookingDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

        public void RemoveProduct(Product product)
        {
            ((BookingDbContext)this.dbContext).Product.Remove(product);
        }

        public void Test()
        {
            // this.dbContext.ChangeTracker.LazyLoadingEnabled = false;
            // this.dbContext.ChangeTracker.Clear();
        }
    }
}