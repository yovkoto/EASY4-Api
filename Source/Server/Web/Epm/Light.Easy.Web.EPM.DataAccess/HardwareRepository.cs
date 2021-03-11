namespace Light.Easy.EPM.DataAccess
{
    using Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class HardwareRepository : EntityFrameworkReadRepository<Hardware, int, EpmDbContext>, IHardwareRepository
    {
        private readonly EpmDbContext dbContext;

        public HardwareRepository(EpmDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Hardware> GetEntities(EpmDbContext context)
        {
            return this.GetDbContext().Set<Hardware>();
        }

        protected override int GetKey(Hardware entity)
        {
            return entity.id;
        }

        protected override EpmDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
