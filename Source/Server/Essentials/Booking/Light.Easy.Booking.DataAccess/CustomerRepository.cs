namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Threading.Tasks;

    public class CustomerRepository : EntityFrameworkReadWriteRepository<Customer, int, DbContext>, ICustomerRepository
    {
        private readonly DbContext dbContext;

        public CustomerRepository(BookingDbContext dbContext)
            => this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

        public async Task<Customer> GetByProccesId(Guid processId)
            => await this.GetEntities(this.GetDbContext())
                .Include(x => x.Contracts)
                .FirstOrDefaultAsync(x => x.ProcessId == processId);

        protected override DbContext GetDbContext()
                    => this.dbContext;

        protected override DbSet<Customer> GetEntities(DbContext context)
            => this.GetDbContext()
                .Set<Customer>();

        protected override int GetKey(Customer entity) => throw new NotImplementedException();

    }
}