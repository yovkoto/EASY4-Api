namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Threading.Tasks;

    public class MnpRepository : EntityFrameworkReadWriteRepository<Mnp, DbContext>, IMnpRepository
    {
        private readonly DbContext dbContext;

        public MnpRepository(BookingDbContext dbContext) => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

    }
}
