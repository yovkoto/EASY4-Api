namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class ContractCancellationRepository : EntityFrameworkReadWriteRepository<ContractCancellation, string, BookingDbContext>, IContractCancellationRepository
    {
        private readonly BookingDbContext dbContext;

        public ContractCancellationRepository(BookingDbContext dbContext)
            : base()
            => this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

        protected override BookingDbContext GetDbContext()
            => this.dbContext;

        protected override DbSet<ContractCancellation> GetEntities(BookingDbContext context)
            => this.GetDbContext()
                .Set<ContractCancellation>();

        protected override string GetKey(ContractCancellation entity) => throw new System.NotImplementedException();
    }
}