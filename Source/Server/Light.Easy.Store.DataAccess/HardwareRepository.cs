namespace Light.Easy.Store.DataAccess
{
    using Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class HardwareRepository : EntityFrameworkReadRepository<Hardware, int, StoreDbContext>, IHardwareRepository
    {
        private readonly StoreDbContext dbContext;

        public HardwareRepository(StoreDbContext dbContext)
            : base()
        {


            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Hardware> GetEntities(StoreDbContext context)
        {
            return this.GetDbContext().Set<Hardware>();
        }

        protected override int GetKey(Hardware entity)
        {
            return entity.Id;
        }

        protected override StoreDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
