namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;

    public class OptionRepository : EntityFrameworkReadWriteRepository<Option, DbContext>, IOptionRepository
    {
        private readonly DbContext dbContext;

        public OptionRepository(EpmDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
