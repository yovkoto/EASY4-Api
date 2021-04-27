namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class ContractCancellationRepository : EntityFrameworkReadWriteRepository<ContractCancellation, string, DbContext>, IContractCancellationRepository
    {
        private readonly DbContext dbContext;

        public ContractCancellationRepository(BookingDbContext dbContext)
            : base()
            => this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

        protected override DbContext GetDbContext()
            => this.dbContext;

        protected override DbSet<ContractCancellation> GetEntities(DbContext context)
            => this.GetDbContext()
                .Set<ContractCancellation>();

        protected override string GetKey(ContractCancellation entity) => throw new NotImplementedException();
    }
}