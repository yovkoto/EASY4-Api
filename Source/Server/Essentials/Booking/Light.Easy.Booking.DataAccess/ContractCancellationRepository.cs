namespace Light.Easy.Booking.DataAccess
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Log.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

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

        public async Task<Contract> GethContract(string customerId, string contractId)
        {
            // var contract = (await this.GetDbContext()
            //     .customers
            //     .Include(x => x.contracts)
            //     .FirstOrDefaultAsync(x => x.customerId == customerId))
            //     .contracts
            //     .FirstOrDefault(x => x.contractId == contractId);

            // return contract;
            return default;
        }

        protected override string GetKey(ContractCancellation entity) => throw new System.NotImplementedException();
    }
}