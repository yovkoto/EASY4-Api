namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.EPM.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class OsfRepository : EntityFrameworkReadWriteRepository<OsfPropertyMap, int, DbContext>, IOsfRepository
    {
        private readonly DbContext dbContext;

        public OsfRepository(EpmDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<OsfPropertyMap> GetEntities(DbContext context)
        {
            return this.GetDbContext().Set<OsfPropertyMap>();
        }

        protected override int GetKey(OsfPropertyMap entity)
        {
            return entity.Id;
        }

        protected override DbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
