namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class HardwareRepository : EntityFrameworkReadWriteRepository<Hardware, int, DbContext>, IHardwareRepository
    {
        private readonly DbContext dbContext;

        public HardwareRepository(EpmDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Hardware> GetEntities(DbContext context)
        {
            return this.GetDbContext().Set<Hardware>();
        }

        protected override int GetKey(Hardware entity)
        {
            return entity.Id;
        }

        protected override DbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
