namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Threading.Tasks;

    public class CustomerRepository : EntityFrameworkReadWriteRepository<Customer, DbContext>, ICustomerRepository
    {
        private readonly DbContext dbContext;

        public CustomerRepository(BookingDbContext dbContext) => this.dbContext = dbContext;

        public async Task<Customer> GetByProccesId(Guid processId) => await this.Query().Include(x => x.Contracts).FirstOrDefaultAsync(x => x.ProcessId == processId);

        protected override DbContext GetDbContext() => this.dbContext;

    }
}