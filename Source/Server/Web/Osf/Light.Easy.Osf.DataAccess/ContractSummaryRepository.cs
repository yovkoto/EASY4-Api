namespace Light.Easy.Osf.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Osf.DataAccess.Abstractions;
    using Light.Easy.Osf.Domain.Entities;

    internal class ContractSummaryRepository : EntityFrameworkReadWriteRepository<ContractSummary, OsfDbContext>, IContractSummaryRepository
    {
        private readonly OsfDbContext dbContext;

        public ContractSummaryRepository(OsfDbContext dbContext) => this.dbContext = dbContext;

        protected override OsfDbContext GetDbContext() => this.dbContext;
    }
}