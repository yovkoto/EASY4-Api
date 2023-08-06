namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.EPM.Abstractions;
    using Microsoft.EntityFrameworkCore;

    public class OsfRepository : EntityFrameworkReadWriteRepository<OsfPropertyMap, DbContext>, IOsfRepository
    {
        private readonly DbContext dbContext;

        public OsfRepository(EpmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
