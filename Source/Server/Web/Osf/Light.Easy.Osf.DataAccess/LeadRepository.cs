namespace Light.Easy.Osf.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Osf.DataAccess.Abstractions;
    using Light.Easy.Osf.Domain.Entities;

    public class LeadRepository : EntityFrameworkReadWriteRepository<Lead, OsfDbContext>, ILeadRepository
    {
        private readonly OsfDbContext dbContext;

        public LeadRepository(OsfDbContext dbContext) => this.dbContext = dbContext;

        protected override OsfDbContext GetDbContext() => this.dbContext;
    }
}