namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;

    public class ContractCancellationRepository : EntityFrameworkReadWriteRepository<ContractCancellation, DbContext>, IContractCancellationRepository
    {
        private readonly DbContext dbContext;

        public ContractCancellationRepository(BookingDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}